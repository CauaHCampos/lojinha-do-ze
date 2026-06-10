# Padrão de Arquitetura e Estrutura de Projeto (Frontend)

Este documento detalha o padrão de arquitetura, estrutura de pastas, convenções e boas práticas adotados no portal do cliente, servindo como guia oficial para a criação de novos projetos e novas features com o mesmo padrão.

---

## 1. Visão Geral da Arquitetura

O projeto é baseado no framework **Next.js (App Router)** com **TypeScript**. A arquitetura é orientada a **Features (Domínios)** e **Camadas de Serviços descentralizadas**, otimizada para escalabilidade, manutenibilidade e alta performance.

### Pilares Principais:
- **Next.js App Router**: Roteamento baseado em arquivos com grupos de rotas (ex: `(private)`, `(public)`).
- **Domain/Feature-Driven Design**: Componentes e lógicas específicas agrupados por funcionalidade/domínio em `src/features`.
- **Camada de Serviços Limpa**: Requisições centralizadas usando **Axios** e gerenciamento de estado assíncrono via **TanStack React Query**.
- **Contextos Scoped (Locais)**: Compartilhamento de estado de página feito por meio de Providers React injetados no nível da pasta da rota.
- **CSS Modules**: Estilização isolada com CSS nativo e encapsulado via `[nome].module.css`.
- **Testes Co-localizados**: Testes unitários e de integração (`vitest` + `React Testing Library`) residindo junto ao código testado.

---

## 2. Estrutura de Pastas Global (`src/`)

```text
src/
├── @types/          # Definições de tipos TypeScript globais
├── __tests__/       # Testes unitários/integração globais (geralmente utils ou helpers core)
├── app/             # Rotas do Next.js (App Router)
│   ├── (private)/   # Grupo de rotas autenticadas (minhas faturas, compras, início)
│   └── (public)/    # Grupo de rotas públicas ou pré-login
├── assets/          # Imagens, vetores (SVG), animações Lottie estáticas
├── auth/            # Helpers de autenticação, decodificação de tokens JWT e interceptores
├── components/      # Componentes genéricos e globais
│   ├── core/        # Componentes base/Design System (Button, Input, Modal, Badge, etc.)
│   └── page-info/   # Componentes estruturais e utilitários globais
├── constants/       # Valores estáticos e constantes compartilhadas
├── contexts/        # Contextos React globais da aplicação
├── enums/           # Enumeradores globais (ex: status de fatura, chaves de localStorage)
├── features/        # Módulos de domínio / Recursos isolados (Core da arquitetura)
├── helpers/         # Funções auxiliares genéricas
├── integrations/    # Integrações externas (ex: configurações do Axios, SDKs)
├── models/          # Interfaces e contratos globais de dados
├── providers/       # Providers React globais (QueryClientProvider, ToastProvider)
├── services/        # Camada de comunicação com APIs externas
└── utils/           # Funções utilitárias reutilizáveis (SEO, formatação de números/datas)
```

---

## 3. Padrão de Feature (`src/features/`)

Em vez de espalhar componentes e lógicas nas pastas globais, tudo o que for de uso exclusivo de uma funcionalidade/domínio deve ficar em `src/features/[feature-name]`.

### Estrutura interna recomendada para uma Feature:
```text
src/features/[feature-name]/
├── components/           # Componentes puramente visuais/reutilizáveis da feature
├── containers/           # Telas complexas ou sub-visões acopladas (ex: pix, boleto)
│   └── [container-name]/
│       ├── index.tsx
│       └── [name].module.css
├── shared/               # Componentes, hooks ou helpers compartilhados apenas dentro dessa feature
│   └── components/
├── services.ts           # Requisições de API específicas desta feature (se não forem globais)
├── types.ts              # Tipos específicos da feature
└── index.ts              # Ponto de entrada exportando o que for público da feature
```

### Exemplo de Componente de Container (`Pix`):
* `src/features/payment/containers/pix/index.tsx`
```tsx
import { Fragment } from "react";
import { Pix as PixIcon } from "@havan/paladinos-react-icons";
import Skeleton from "react-loading-skeleton";
import Image from "next/image";
import classes from "./payment_pix.module.css";

interface Props {
  isLoading: boolean;
  value?: number;
  code?: string;
  qrCode?: string;
}

export function Pix({ code, qrCode, isLoading, value }: Readonly<Props>) {
  return (
    <section className={classes.wrapper}>
      <div className={classes.header}>
        <h2>Pagar com Pix</h2>
        {isLoading ? <Skeleton height={36} width={100} /> : value && <h3>R$ {value}</h3>}
      </div>
      
      <div className={classes.code_wrapper}>
        {/* Renderização do código e QR code */}
      </div>
    </section>
  );
}
```

---

## 4. Padrão de Rota e Estado Scoped (`src/app/`)

As páginas utilizam rotas do Next.js. Quando uma rota/página requer estado complexo ou compartilhamento de dados entre subcomponentes, adota-se o padrão de **Provider Scoped**:

### Exemplo de Rota Autônoma:
* `src/app/(private)/minhas-faturas/`
  * `context.tsx` — Declara o tipo de estado e cria o contexto React.
  * `provider.tsx` — Busca os dados da API (via `useQuery`) e provê o estado aos filhos.
  * `hook.ts` — Hook customizado facilitando o acesso ao contexto (`useFaturas`).
  * `page.tsx` — Componente principal da página (`"use client"`), envolvido pelo `FaturaProvider`.
  * `my_invoices.module.css` — Estilização específica da página.

#### `context.tsx`
```tsx
"use client";
import { createContext } from "react";
import { InvoiceHeader } from "@/services/user/invoices/types";

export interface FaturaState extends InvoiceHeader {
  isSelected: boolean;
}

export interface FaturaContextData {
  faturas?: FaturaState[];
}

export const FaturaContext = createContext<FaturaContextData>({} as FaturaContextData);
```

#### `provider.tsx`
```tsx
"use client";
import { PropsWithChildren, useMemo } from "react";
import { useQuery } from "@tanstack/react-query";
import { FaturaContext } from "./context";
import services from "@/services";

export default function FaturaProvider({ children }: Readonly<PropsWithChildren>) {
  const { data: faturas } = useQuery({
    queryKey: ["invoice_summaries"],
    queryFn: () => services.user.invoices.summary().then(res => res.data.result),
    staleTime: 1000 * 60 * 30, // 30 min
  });

  const providerValues = useMemo(() => ({ faturas }), [faturas]);

  return (
    <FaturaContext.Provider value={providerValues}>
      {children}
    </FaturaContext.Provider>
  );
}
```

---

## 5. Camada de Serviços (`src/services/`)

A comunicação externa é centralizada em módulos sob a pasta `src/services/`.

1. **Instância HTTP**: Gerida pelo Axios em `src/integrations/axios/instance.ts`. São disponibilizados clientes pré-configurados como:
   - `unauthenticated`: Para endpoints públicos.
   - `authenticated`: Inclui tokens de acesso do usuário.
   - `authenticatedWithCpf`: Utilizado em chamadas que exigem contexto adicional de CPF.
2. **Gateway**: Abstraído em `src/services/gateway.ts`.
3. **Módulos de Serviço**: Cada módulo exporta funções com endpoints tipados.

#### Exemplo: `src/services/user/invoices/index.ts`
```typescript
import { authenticated } from "@/services/gateway";
import type { InvoiceHeaderResponse } from "./types";

const endpoints = {
  summary: () =>
    authenticated.get<InvoiceHeaderResponse>("/fatura/api/v2/cabecalho"),
};

export default endpoints;
```

#### Agregação de Serviços: `src/services/index.ts`
Todos os módulos são consolidados em um objeto global de serviços para facilitar a importação:
```typescript
import user from "./user";
import faq from "./faq";

const services = {
  user,
  faq,
};

export default services;
```

---

## 6. Padrão de Estilização (CSS Modules)

Evita-se estilos globais soltos e ad-hoc classes. Cada componente ou container possui seu respectivo arquivo CSS modular:

- Extensão: `[component_name].module.css`
- Importação: `import classes from "./[component_name].module.css"`
- Uso: `<div className={classes.container}>...</div>`

---

## 7. Estrutura de Testes (`vitest`)

Os testes são escritos utilizando **Vitest** e **React Testing Library** para testes unitários de funções puras e de comportamento/renderização de componentes.

### Convenções de Testes:
- **Localização**: Arquivos de teste de componentes/features devem ser colocados na mesma pasta do componente (ex: `nps.test.tsx` ao lado de `index.tsx` do NPS).
- **Tipos de Arquivos**: `*.test.ts` para lógicas e helpers, e `*.test.tsx` para componentes visuais.

#### Exemplo de Teste de Componente:
```tsx
import { describe, expect, test, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import { BannerNPS } from ".";

describe("Banner NPS", () => {
  test("Deve renderizar o botão de resposta", async () => {
    render(<BannerNPS hashNps="123" name="Cliente" origin="Logado" onSuccessCallback={() => {}} />);
    
    const button = await screen.findByText("Responder agora");
    expect(button).toBeInTheDocument();
  });
});
```

---

## 8. Boas Práticas e Convenções de Código

1. **SEO nas Páginas**:
   Toda página deve atualizar dinamicamente o título usando a função utilitária `changePageTitle`:
   ```tsx
   useEffect(() => {
     changePageTitle("Título da Página");
   }, []);
   ```
2. **Propriedades Imutáveis**:
   Defina as props de componentes React usando `Readonly<Props>` para garantir imutabilidade:
   ```tsx
   export function MyComponent({ title }: Readonly<Props>) { ... }
   ```
3. **Diretiva `"use client"`**:
   Páginas e componentes interativos (que usem hooks como `useState`, `useEffect`, `useContext`) devem conter obrigatoriamente a diretiva `"use client"` na primeira linha do arquivo.
4. **Resolução de Caminhos (Alias)**:
   Sempre use `@/` para referenciar a raiz do código (`src/`), evitando caminhos relativos complexos (ex: `../../../../components` vira `@/components`).
