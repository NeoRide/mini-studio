import asyncio

from langchain_core.language_models.fake_chat_models import GenericFakeChatModel
from langchain_core.messages import AIMessage, HumanMessage

from graph import build_graph


def test_le_graphe_ajoute_la_reponse_du_llm_a_l_historique():
    graph = build_graph(GenericFakeChatModel(messages=iter(["Bonjour Thomas"])))

    result = asyncio.run(graph.ainvoke({"messages": [HumanMessage("Salut")]}))

    messages = result["messages"]
    assert len(messages) == 2
    assert messages[0].content == "Salut"
    assert isinstance(messages[1], AIMessage)
    assert messages[1].content == "Bonjour Thomas"
