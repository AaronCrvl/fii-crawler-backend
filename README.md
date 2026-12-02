# 📈fiiCrawlerAPI 

[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=duplicated_lines_density)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Vulnerabilities](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=vulnerabilities)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Bugs](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=bugs)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)
[![Code Smells](https://sonarcloud.io/api/project_badges/measure?project=AaronCrvl_fii-crawler-backend&metric=code_smells)](https://sonarcloud.io/summary/new_code?id=AaronCrvl_fii-crawler-backend)

Este projeto é uma api Asp Net Core feito para suportar uma [aplicação front end em React Js](https://github.com/AaronCrvl/fii-crawler-web). 

Neste projeto trabalho conceitos como o padrão a transmissão de informações entre aplicações via api, o conjunto de restrições de arquitetura REST, o framework Puppeteer, utilizado para trabalhar com web sraping e web crawling e o gerenciamento de tarefas em background da aplicação através do framwework Quartz.NET.

O gerenciamento de banco de dados será feito pelo framework ORM DapperSimpleCRUD.

## 🧪 Tecnologias
O projeto foi desenvolvido utilizando as seguintes tecnologias:

- [.NET 10](https://dotnet.microsoft.com/pt-br/)
- [ASP Net Core](https://dotnet.microsoft.com/pt-br/learn/aspnet/what-is-aspnet-core)
- [PuppeteerSharp](https://www.puppeteersharp.com/)
- [Quartz](https://www.quartz-scheduler.net/)
- [DapperCRUD](https://github.com/ericdc1/Dapper.SimpleCRUD/)
- [Docker](https://www.docker.com/)


## 🚀 Iniciando a Aplicação
Clone o repositório e inicie a aplicação através do [Visual Studio](https://visualstudio.microsoft.com/pt-br/vs/older-downloads/), segue comando abaixo.

```
gh repo clone AaronCrvl/fii-crawler-backend
``` 

Ou suba a api com o Docker, o Swagger fica disponível em http://localhost:5000/swagger.

```
docker compose up --build
```


## 🚧 Arquitetura do Projeto
![ArquiteturaFiiCrawler drawio](https://github.com/AaronCrvl/fii-crawler-backend/assets/72924198/2393def3-9c46-47de-91cb-39d7cef2564a)

## 🏛️ Organização do Projeto
A solução é dividida em camadas, numa organização inspirada na Clean Architecture:

- **fiiCrawlerCore:** os modelos e as interfaces (contratos) da aplicação. Não depende de nenhuma outra camada.
- **fiiCrawlerInfrastructure:** tudo que conversa com o mundo de fora, como o web crawler com o Puppeteer, o cache em arquivo, o banco de dados com o Dapper, o Quartz e a geração do token JWT.
- **fiiCrawlerApi:** as controllers e a configuração da api. Ela só registra as dependências e usa as interfaces do Core.

A dependência vai sempre no mesmo sentido: **Api → Infrastructure → Core**.

## 📸 Capturas de Tela
![Swagger da fiiCrawlerAPI](imagens/swagger.png)

## 🧹 Revisão para o Portfólio
Este é um projeto antigo, que desenvolvi entre setembro e novembro de 2023. Em dezembro de 2026 voltei nele para fazer uma limpeza e deixá-lo apresentável no meu portfólio, sem mudar a ideia original:

- Separei a solução em Core, Infrastructure e Api, com injeção de dependência através das interfaces do Core
- Atualizei do .NET 5 para o .NET 10
- Removi os arquivos do Visual Studio e de build que estavam versionados e converti os arquivos para UTF-8
- Corrigi alguns bugs, como rotas GET recebendo dados pelo corpo da requisição, a busca de fundo que retornava erro justamente quando encontrava o FII, consultas SQL que não batiam com as tabelas e caminhos do cache que só funcionavam no Windows
- Encapsulei a api com o Docker

As funcionalidades que dependem do web crawler ao vivo precisam do Google Chrome instalado (o caminho pode ser informado pela variável `CHROME_PATH`) e o site consultado pode ter mudado desde 2023.
