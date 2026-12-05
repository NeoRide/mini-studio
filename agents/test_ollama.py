import httpx
import pytest
from fastapi.testclient import TestClient

from main import app


def ollama_disponible() -> bool:
    try:
        return httpx.get("http://localhost:11434", timeout=1).status_code == 200
    except httpx.HTTPError:
        return False


# Test d'intégration : appelle le vrai modèle, ignoré si Ollama n'est pas lancé.
@pytest.mark.skipif(not ollama_disponible(), reason="Ollama n'est pas lancé")
def test_chat_avec_le_vrai_modele():
    client = TestClient(app)

    response = client.post(
        "/chat",
        json={"model": "qwen3.5", "message": "Quelle est la capitale de la France ? Un mot."},
    )

    assert response.status_code == 200
    # Un vrai LLM n'est pas déterministe : on cherche un mot-clé, pas une phrase exacte.
    assert "paris" in response.json()["reply"].lower()
