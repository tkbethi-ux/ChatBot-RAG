# In-Memory RAG Chatbot (ASP.NET Core + OpenAI)

A lightweight **Retrieval-Augmented Generation (RAG)** chatbot built using **ASP.NET Core**, **OpenAI**, and **in-memory storage**.

This application answers user questions by:

- Searching your provided documents

- Retrieving the most relevant information

- Generating accurate, grounded responses using OpenAI

It also supports **general ChatGPT-style responses** for non-product-related questions.

---

## ✨ Features

- 🧠 **RAG-based Question Answering**

- 📄 Uses **your documents** (TXT / Markdown)

- 💬 **Chat-style web UI** (conversation-based)

- ⚡ **No database required** (in-memory index)

- 🔄 Automatic document indexing on startup

- 📚 Source citations for answers

- 🌐 Simple web interface (HTML + JavaScript)

- 🔐 OpenAI API key via configuration

- 🧩 Clean architecture (services, controllers, models)

---

## 🏗️ Architecture Overview

User (Browser)

↓

Web UI (index.html)

↓

ASP.NET Core API

↓

Retriever (In-Memory)

↓

OpenAI (Embeddings + Answers)

markdown

Copy code

**Key components:**

- **Document Chunking** -- splits files into manageable pieces

- **Embeddings** -- converts text into vectors

- **Retrieval** -- finds the most relevant chunks

- **Generation** -- produces a human-readable answer

---

## 📂 Project Structure

InMemoryRagBot/

│

├── Program.cs

├── appsettings.json

├── wwwroot/

│ └── index.html # Chat UI

│

├── docs/ # Your knowledge base

│ └── *.txt / *.md

│

├── Controllers/

│ ├── ChatController.cs

│ └── StatusController.cs

│

├── Services/

│ ├── OpenAIClient.cs

│ ├── IndexBuildHostedService.cs

│ ├── Retriever.cs

│ ├── EmbeddingService.cs

│ ├── AnswerService.cs

│ └── Chunker.cs

│

├── Models/

│ ├── ChatRequest.cs

│ ├── KnowledgeChunk.cs

│ ├── RagAnswer.cs

│ └── RagSource.cs

│

└── Options/

└── OpenAIOptions.cs

yaml

Copy code

---

## 🚀 Getting Started

### 1️⃣ Prerequisites

- .NET 8 SDK (or latest LTS)

- OpenAI API key

- Internet connection

---

### 2️⃣ Clone the Repository

```bash

git clone https://github.com/your-username/in-memory-rag-bot.git
```
cd in-memory-rag-bot

3️⃣ Configure OpenAI

Edit appsettings.json:

json

Copy code

{

  "OpenAI": {

    "ApiKey": "YOUR_OPENAI_API_KEY",

    "EmbeddingModel": "text-embedding-3-small",

    "ChatModel": "gpt-4.1-mini",

    "TopK": 6

  }

}

⚠️ Never commit real API keys to public repositories

---

4️⃣ Add Your Documents

Put your knowledge files in the docs/ folder:

sql

Copy code

docs/

├── faq.txt

├── troubleshooting.md

└── user-guide.txt

---

Supported formats:

.txt

.md

---

5️⃣ Run the Application

bash

Copy code

dotnet run

The browser will open automatically at:

arduino

Copy code

https://localhost:<port>/

🖥️ Using the Chat UI

Type a question in the input box

Press Enter or click Send

Continue the conversation naturally

The bot will:

Use documents when relevant

Cite sources

Fall back to general ChatGPT-style answers for non-product questions

🔎 Endpoints

Endpoint  Method  Description

/  GET  Chat web interface

/chat  POST  Ask a question

/status  GET  Index loading status

Example /chat request:

json

Copy code

{

  "question": "How do I reset my password?"

}

---

🧠 Knowledge Behavior

Product-related questions

Answered only using documents

Includes citations

Avoids hallucination

General questions

Answered like ChatGPT

Helpful suggestions and explanations

Clearly separated from official product info

---

⚠️ Limitations

In-memory storage (data resets on restart)

Requires OpenAI API credits

Not intended for large document sets (yet)

---

🛣️ Future Improvements

Persistent vector database (PostgreSQL / pgvector)

Conversation memory per user

Document upload via UI

Authentication & role-based access

Streaming responses

Multi-tenant support

---

🧩 Why In-Memory RAG?

This design is ideal for:

Learning RAG concepts

Prototyping support bots

Internal demos

---

Proof-of-concepts

You can later swap the in-memory index with a database without changing the API design.

---

📜 License

MIT License (or choose your own)

---

🙌 Acknowledgements

OpenAI API

ASP.NET Core

Retrieval-Augmented Generation research