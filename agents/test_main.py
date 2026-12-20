from fastapi.testclient import TestClient
from langchain_core.language_models.fake_chat_models import GenericFakeChatModel

from graph import build_graph
from main import app, get_graph

client = TestClient(app)


def test_health_renvoie_ok():
    response = client.get("/health")

    assert response.status_code == 200
    assert response.json() == {"status": "ok"}


def test_chat_renvoie_la_reponse_de_l_agent():
    fake = build_graph(GenericFakeChatModel(messages=iter(["Réponse de test"])))
    app.dependency_overrides[get_graph] = lambda: fake
    try:
        response = client.post("/chat", json={"model": "gpt-4o", "message": "Bonjour"})

        assert response.status_code == 200
        assert response.json() == {"reply": "Réponse de test"}
    finally:
        app.dependency_overrides.clear()


def test_chat_message_vide_renvoie_422():
    response = client.post("/chat", json={"model": "gpt-4o", "message": ""})

    assert response.status_code == 422
