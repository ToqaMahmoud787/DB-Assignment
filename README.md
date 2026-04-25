# 🌍 Blocked Countries & IP Validation API

## 📌 Overview

This project is a .NET Core Web API that manages blocked countries and validates IP addresses using a third-party geolocation API.

The system uses **in-memory storage** (no database) and integrates with an external API to detect the country of an IP address.

---

## 🚀 Features

### ✅ Country Management

* Add a blocked country
* Remove a blocked country
* Get all blocked countries
* Pagination & search support

### 🌐 IP Lookup

* Get country information from an IP address
* Automatically detect client IP if not provided

### 🚫 Block Verification

* Check if a user’s IP is blocked based on country

### 📊 Logging

* Log blocked access attempts including:

  * IP Address
  * Timestamp
  * Country Code
  * Block Status
  * User Agent

### ⏳ Temporary Blocking

* Block a country for a limited time
* Background service removes expired blocks automatically

---

## 🛠️ Technologies Used

*.NET 9 Web API
* In-Memory Storage (Concurrent Collections)
* HttpClient
* Swagger (API Documentation)
* External API: ipapi / IPGeolocation

---

## 📂 Project Structure

```
Controllers/
Services/
Repositories/
Models/
BackgroundServices/
```

---

## 🔗 API Endpoints

### 📍 Countries

| Method | Endpoint                      | Description               |
| ------ | ----------------------------- | ------------------------- |
| POST   | `/api/countries/block`        | Add blocked country       |
| DELETE | `/api/countries/block/{code}` | Remove blocked country    |
| GET    | `/api/countries/blocked`      | Get all blocked countries |

---

### 🌍 IP

| Method | Endpoint                           | Description                    |
| ------ | ---------------------------------- | ------------------------------ |
| GET    | `/api/ip/lookup?ipAddress=8.8.8.8` | Get country from IP            |
| GET    | `/api/ip/check-block`              | Check if current IP is blocked |

---

### 📊 Logs

| Method | Endpoint                     | Description               |
| ------ | ---------------------------- | ------------------------- |
| GET    | `/api/logs/blocked-attempts` | Get blocked attempts logs |

---

### ⏳ Temporary Block

| Method | Endpoint                        | Description                 |
| ------ | ------------------------------- | --------------------------- |
| POST   | `/api/countries/temporal-block` | Temporarily block a country |

---

## ⚙️ Setup Instructions

1. Clone the repository:

```
git clone https://github.com/ToqaMahmoud787/BD-Assignment.git
```

2. Navigate to project:

```
cd BD-Assignment
```

3. Run the project:

```
dotnet run
```

4. Open Swagger:

```
https://localhost:{port}/swagger
```

---


## 👩‍💻 Author

Developed by Toqa Mahmoud


---
