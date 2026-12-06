# Frontend

Portal Angular 21 da carteira de cobrança. · *Angular 21 portal for the collection wallet.*

## Português

```bash
npm ci
npm start      # http://localhost:4200, com /api encaminhado para http://localhost:5283
npm test -- --watch=false --browsers=ChromeHeadless
npm run build
```

- `src/app/core`: modelos, serviços, guardas e interceptador.
- `src/app/features`: `home`, `auth`, `dashboard` (fluxo da carteira) e `admin`.
- `src/app/shared`: layout e componentes comuns.
- `src/tests`: testes de unidade e de integração.

Requer Node.js 22. Detalhes em [Frontend](../gitpagedocs/docs/versions/1.0.0/pt/frontend.md).

## English

```bash
npm ci
npm start      # http://localhost:4200, with /api forwarded to http://localhost:5283
npm test -- --watch=false --browsers=ChromeHeadless
npm run build
```

- `src/app/core`: models, services, guards and interceptor.
- `src/app/features`: `home`, `auth`, `dashboard` (wallet flow) and `admin`.
- `src/app/shared`: layout and common components.
- `src/tests`: unit and integration tests.

Requires Node.js 22. Details in [Frontend](../gitpagedocs/docs/versions/1.0.0/en/frontend.md).
