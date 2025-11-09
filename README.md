PlantScheduler
===============

A small multi-project solution demonstrating a plant scheduling API + React UI. This workspace includes a local developer experience so you can run the backend + frontend end-to-end without Azure and persist data to a JSON file for demo purposes.

Contents
--------
- `PlantSchedulerAPI` — ASP.NET Core Web API.
- `plantschedulerui` — React frontend (Create React App).
- `Cosmos/` — abstraction and adapters for Cosmos DB. This repo adds two local implementations used for development:
  - `InMemoryCosmosClient` (pure in-memory)
  - `JsonFileCosmosClient` (persists data to `%LOCALAPPDATA%\PlantScheduler\plantstore.json`)

Quick start
-----------
From the repository root in PowerShell run:

```
.\start-dev.ps1
```

This starts the API (https://localhost:5001) and the UI (https://localhost:3000). The startup script configures development environment variables and uses the JSON file store by default so data persists across API restarts.

Manual start (two windows)
-------------------------
1) Start the API (file-backed store):

```
#$env:PLANTSCHEDULER_USE_FILESTORE='true'
#$env:ASPNETCORE_URLS='https://localhost:5001'
dotnet run --project .\PlantSchedulerAPI\PlantSchedulerAPI.csproj
```

2) Start the UI:

```
cd .\plantschedulerui
npm install   # only first time
$env:HTTPS='true'
npm start
```

Where data is stored
---------------------
When using the JSON file store the data file is:

```
%LOCALAPPDATA%\PlantScheduler\plantstore.json
```

API endpoints used by the demo UI
---------------------------------
- `PUT /api/v1/plants/{userId}/{plantName}` — create plant (body: PlantInformationContract JSON)
- `GET /api/v1/plants/{userId}/all` — return list of plant names for the user

Notes
-----
- The original Cosmos DB adapter and credentials remain in the repo. Do not publish secrets. If you enable real Cosmos usage, supply credentials via environment variables or secure configuration.
- The JSON file store is intended for local demos only and is not a replacement for a real database.

