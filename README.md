<!--
🌐 [English](#-english) | [Português](#-português)
-->

<p align="center">
  <a href="#-português">🇧🇷 Português</a>
  <br/><br/>
  <img src="https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white" alt=".NET Badge" />
  <img src="https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C# Badge" />
  <img src="https://img.shields.io/badge/angular-%23DD0031.svg?style=for-the-badge&logo=angular&logoColor=white" alt="Angular Badge" />
  <img src="https://img.shields.io/badge/MongoDB-%2347A248.svg?style=for-the-badge&logo=mongodb&logoColor=white" alt="MongoDB Badge" />
  <img src="https://img.shields.io/badge/Rabbitmq-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white" alt="RabbitMQ Badge" />
</p>

<!-- Adicione aqui uma imagem ilustrativa do projeto se desejar -->
<!-- <img width="1080" height="758" src="CAMINHO_DA_IMAGEM_EXEMPLO"/> -->
<img width="1080" height="760" alt="Cover" src="https://github.com/user-attachments/assets/5a4c2d24-eb6e-4d16-a79e-57b0b70f395c" />


---

## 🇺🇸 English

### 🛠️ Project Description

**TicketingPlatform** is a full-stack web application designed for managing support tickets. The system provides three main dashboards: Administrator, Technician, and Client, each tailored for their specific roles in the ticket management process. The platform allows users to create, track, and resolve tickets efficiently, offering a responsive and modern user experience.

### 🛠️ Tools and Technologies Used

- **Backend:**
  - **.NET / C#** 💻 — Core platform for the API
  - **ASP.NET Core** 🌐 — REST API framework
  - **MongoDB** 🍃 — NoSQL database for ticket data storage
  - **AutoMapper** 🔄 — Object mapping (Entities to DTOs)

- **Frontend:**
  - **Angular** 🅰️ — SPA framework for the user interface
  - **TypeScript** ⌨️ — Main frontend programming language
  - **HTML & SCSS** 🎨 — Structure and style the app
  - **PrimeNG** ✨ — Angular UI component library

### 🏛️ Project Architecture

The project is structured using modern design principles, separating backend and frontend responsibilities.

#### Backend Architecture (Clean Architecture)
The API follows the **Clean Architecture** principles, splitting responsibilities into distinct layers:
- **Domain**: Core business logic and entities (e.g., `TicketEntity`), independent of external resources.
- **Application**: Orchestrates data flow and implements use cases (services), dependent only on Domain.
- **Infrastructure**: Handles external concerns like database access (MongoDB repositories), messaging, and file storage.
- **API**: Entry point exposing REST endpoints, handling requests/responses, connecting all layers via **Dependency Injection**.

#### Frontend Architecture
The frontend is built with Angular, following standard architecture:
- **Components**: Reusable UI blocks (e.g., ticket list, ticket creation form, dashboards).
- **Services**: Handle business logic and API communication (`TicketService`, etc.).
- **State Management**: Usage of `localStorage` or similar for session persistence and user experience.

---

## 🇧🇷 Português

### 🛠️ Descrição do Projeto

**TicketingPlatform** é uma aplicação web full-stack para gestão de chamados. O sistema oferece três principais painéis: Administrador, Técnico e Cliente, cada um com funcionalidades específicas para o gerenciamento dos tickets. A plataforma permite a criação, acompanhamento e resolução eficiente de chamados, proporcionando uma experiência moderna e responsiva para os usuários.

### 🛠️ Ferramentas e Tecnologias Utilizadas

- **Backend:**
  - **.NET / C#** 💻 — Plataforma principal da API
  - **ASP.NET Core** 🌐 — Framework para construção da API REST
  - **MongoDB** 🍃 — Banco de dados NoSQL para armazenamento dos tickets
  - **AutoMapper** 🔄 — Mapeamento de objetos (Entidades para DTOs)

- **Frontend:**
  - **Angular** 🅰️ — Framework SPA para interface do usuário
  - **TypeScript** ⌨️ — Linguagem principal do frontend
  - **HTML & SCSS** 🎨 — Estrutura e estilização da aplicação
  - **PrimeNG** ✨ — Biblioteca de componentes UI para Angular

### 🏛️ Descrição da Arquitetura

O projeto é estruturado segundo princípios modernos de design, separando as responsabilidades de backend e frontend.

#### Arquitetura do Backend (Clean Architecture)
A API segue os princípios da **Clean Architecture**, separando responsabilidades em camadas:
- **Domain**: Lógica de negócio principal e entidades (ex: `TicketEntity`), sem dependências externas.
- **Application**: Orquestra o fluxo de dados e implementa os casos de uso (serviços), dependendo apenas da camada Domain.
- **Infrastructure**: Lida com acessos externos como banco de dados (repositórios MongoDB), mensageria e armazenamento.
- **API**: Ponto de entrada, responsável por expor endpoints REST, conectar todas as camadas via **Injeção de Dependência**.

#### Arquitetura do Frontend
O frontend é desenvolvido com Angular, seguindo a arquitetura padrão:
- **Components**: Blocos reutilizáveis de UI (ex: lista de tickets, formulário de criação, dashboards).
- **Services**: Lógica de negócio e comunicação com a API (`TicketService`, etc.).
- **Gerenciamento de Estado**: Uso de `localStorage` ou similar para persistência de sessão e experiência do usuário.

---

<p align="center">
  <a href="#-english">⬆️ Back to top</a>
</p>
