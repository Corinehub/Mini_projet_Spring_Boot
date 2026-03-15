# Mini-Projet — Architecture Microservices

Plateforme de gestion de commandes distribuée avec deux services indépendants.

## Architecture

```
Client (Postman / Swagger)
        |
        v
+----------------------+
| Service Commandes    |
| .NET 8 — Port 5000   |
| orders_db (MySQL)    |
+----------+-----------+
           |
           | HTTP REST
           v
+----------------------+
| Service Catalogue    |
| Spring Boot — 8080   |
| catalog_db (MySQL)   |
+----------------------+
```

## Structure du projet

```
mini-projet/
├── catalog-service/      ← Spring Boot (Java 17)
├── order-service/        ← ASP.NET Core (.NET 8)
├── database/
│   └── init.sql          ← Script SQL complet
└── README.md
```

---

## ÉTAPE 1 — Initialiser les bases de données

Ouvrir MySQL Workbench et exécuter le fichier `database/init.sql`.

Il crée automatiquement :
- `catalog_db` avec la table `products` et 5 produits de test
- `orders_db` avec la table `orders`

---

## ÉTAPE 2 — Configurer les mots de passe

### catalog-service
Fichier : `catalog-service/src/main/resources/application.properties`
```properties
spring.datasource.password=VOTRE_MOT_DE_PASSE
```

### order-service
Fichier : `order-service/appsettings.json`
```json
"OrdersDB": "server=localhost;port=3306;database=orders_db;user=root;password=VOTRE_MOT_DE_PASSE;"
```

---

## ÉTAPE 3 — Lancer le Service Catalogue (Spring Boot)

```bash
cd catalog-service
./mvnw spring-boot:run
```

Swagger disponible : http://localhost:8080/swagger-ui.html

---

## ÉTAPE 4 — Lancer le Service Commandes (.NET)

```bash
cd order-service
dotnet restore
dotnet run
```

Swagger disponible : http://localhost:5000/swagger

---

## Endpoints

### Service Catalogue (port 8080)

| Méthode | URL | Description |
|---------|-----|-------------|
| GET | /api/products | Lister tous les produits |
| GET | /api/products/{id} | Obtenir un produit |
| POST | /api/products | Ajouter un produit |
| PUT | /api/products/{id}/stock | Mettre à jour le stock |
| DELETE | /api/products/{id} | Supprimer un produit |

### Service Commandes (port 5000)

| Méthode | URL | Description |
|---------|-----|-------------|
| GET | /api/orders | Lister toutes les commandes |
| GET | /api/orders/{id} | Obtenir une commande |
| POST | /api/orders | Créer une commande |

---

## Exemples de requêtes Postman

### Ajouter un produit
```
POST http://localhost:8080/api/products
Content-Type: application/json

{
  "name": "Laptop Dell",
  "description": "Laptop i7 16GB RAM",
  "price": 1200,
  "stock": 15
}
```

### Créer une commande
```
POST http://localhost:5000/api/orders
Content-Type: application/json

{
  "productId": 1,
  "quantity": 2
}
```

### Réponse attendue
```json
{
  "id": 1,
  "productId": 1,
  "productName": "Laptop Dell",
  "quantity": 2,
  "unitPrice": 1200.0,
  "totalPrice": 2400.0,
  "orderDate": "2026-03-15T10:00:00"
}
```

---

## Gestion des erreurs

| Code | Message | Cause |
|------|---------|-------|
| 404 | Produit inexistant | productId introuvable dans le catalogue |
| 400 | Stock insuffisant | quantity > stock disponible |
| 503 | Service catalogue indisponible | Spring Boot non démarré |
