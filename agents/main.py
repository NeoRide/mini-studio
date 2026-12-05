from itertools import cycle

from fastapi import Depends, FastAPI
from langchain_core.language_models.fake_chat_models import GenericFakeChatModel
from langchain_core.messages import HumanMessage
from pydantic import BaseModel, Field
from graph import build_graph

app = FastAPI(title="MiniStudio Agents")
_graph = build_graph(GenericFakeChatModel(messages=cycle(["Je suis un faux LLM"])))

def get_graph():
    return _graph

class ChatRequest(BaseModel):
    model: str
    message: str = Field(min_length=1)


class ChatResponse(BaseModel):
    reply: str


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/chat")
def chat(req: ChatRequest, graph=Depends(get_graph)) -> ChatResponse:
    result = graph.invoke({"messages": [HumanMessage(req.message)]})
    response = result["messages"][-1]
    return ChatResponse(reply=response.content)