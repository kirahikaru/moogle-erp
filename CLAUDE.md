# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview




## Commands

```bash
dotnet build MoogleKhErp.sln


```


## Solution Structure

```
CoreLibrary/DataLayer/        # Shared data access layer (used by all web apps)
WebApp/MoogleERP/             # Main ERP — Blazor Server host + WebAssembly client
WebApp/MoogleERP/MoogleERP    # Moogle ERP App - Blazor Server Side
WebApp/MoogleERP/MoogleERP/Components/Pages     # Moogle ERP App - All Blazor Front-end UI Pages
WebApp/PruIT_CMDB_ITSM/       # IT CMDB/ITSM app — same pattern as MoogleERP
MauiApp/MoogleMAUI/           # Cross-platform mobile app (.NET MAUI)
```

## Architecture



```











