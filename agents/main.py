import os
from fastapi import Depends, FastAPI
from langchain_core.messages import HumanMessage
from pydantic import BaseModel, Field
from graph import build_graph
from langchain_ollama import ChatOllama

app = FastAPI(title="MiniStudio Agents")

OLLAMA_MODEL = os.environ.get("OLLAMA_MODEL", "qwen3.5")

_graph = build_graph(ChatOllama(model=OLLAMA_MODEL, reasoning=False))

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
async def chat(req: ChatRequest, graph=Depends(get_graph)) -> ChatResponse:
    result = await graph.ainvoke({"messages": [HumanMessage(req.message)]})
    response = result["messages"][-1]
    return ChatResponse(reply=response.content)