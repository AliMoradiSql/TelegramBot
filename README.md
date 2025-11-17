# ShopBot - ربات تلگرام فروشگاه

ربات تلگرام برای فروشگاه پوشاک زنانه که با .NET 9 و MongoDB توسعه یافته است.

## 🚀 ویژگی‌های پروژه

- ربات تلگرام با قابلیت فروش محصولات
- مدیریت محصولات، دسته‌بندی‌ها و سفارشات
- سبد خرید و پردازش سفارشات
- پایگاه داده MongoDB
- کش Redis (اختیاری)
- API RESTful با Swagger
- Docker support

## 📋 پیش‌نیازها

قبل از اجرای پروژه، موارد زیر را نصب کنید:

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MongoDB](https://www.mongodb.com/try/download/community) یا MongoDB Atlas
- [Redis](https://redis.io/download) (اختیاری - برای کش)
- [Docker](https://www.docker.com/get-started) (اختیاری - برای containerization)

## ⚙️ تنظیمات اولیه

### 1. کلون کردن پروژه

```bash
git clone [repository-url]
cd "Telegram robot"
```

### 2. ایجاد ربات تلگرام

1. به [@BotFather](https://t.me/botfather) در تلگرام پیام دهید
2. دستور `/newbot` را ارسال کنید
3. نام ربات و username را وارد کنید
4. توکن دریافتی را کپی کنید

### 3. تنظیم فایل Configuration

فایل `src/ShopBot.API/appsettings.json` را ویرایش کنید:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "TelegramBotToken": "YOUR_BOT_TOKEN_HERE",
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017"
  },
  "MongoDbSettings": {
    "ConnectionString": "",
    "DatabaseName": "ShopBot"
  },
  "TelegramWebhook": {
    "WebhookUrl": "https://yourdomain.com/api/telegram/webhook",
    "SecretToken": "YOUR_SECRET_TOKEN"
  }
}
```

**⚠️ مهم:** توکن ربات خود را جایگزین `YOUR_BOT_TOKEN_HERE` کنید.

## 🏃‍♂️ اجرای پروژه

### روش 1: اجرای محلی

1. **نصب پکیج‌ها:**
```bash
dotnet restore
```

2. **بیلد پروژه:**
```bash
dotnet build
```

3. **اجرای پروژه:**
```bash
cd src/ShopBot.API
dotnet run
```

پروژه روی آدرس‌های زیر در دسترس است:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

### روش 2: اجرای با Docker

```bash
docker-compose up -d
```

## 🔧 تنظیم Webhook (برای Production)

برای استفاده در محیط production، باید webhook تنظیم کنید:

1. دامنه یا IP عمومی داشته باشید
2. SSL certificate نصب کنید
3. webhook URL را در `appsettings.json` تنظیم کنید
4. از endpoint زیر برای تنظیم webhook استفاده کنید:

```
POST /api/webhook/setup
```

## 📚 API Endpoints

### Telegram Webhook
- `POST /api/telegram/webhook` - دریافت آپدیت‌های تلگرام

### Products
- `GET /api/products` - دریافت لیست محصولات
- `POST /api/products` - ایجاد محصول جدید
- `GET /api/products/{id}` - دریافت جزئیات محصول
- `PUT /api/products/{id}` - ویرایش محصول
- `DELETE /api/products/{id}` - حذف محصول

### Categories
- `GET /api/categories` - دریافت دسته‌بندی‌ها
- `POST /api/categories` - ایجاد دسته‌بندی جدید

### Carts
- `GET /api/carts/{userId}` - دریافت سبد خرید
- `POST /api/carts/{userId}/items` - افزودن به سبد خرید
- `DELETE /api/carts/{userId}/items/{productId}` - حذف از سبد خرید

### Orders
- `GET /api/orders/{userId}` - دریافت سفارشات کاربر
- `POST /api/orders` - ایجاد سفارش جدید

## 🤖 دستورات ربات تلگرام

- `/start` - شروع و ثبت‌نام
- `/menu` - نمایش منوی اصلی
- `/help` - راهنمای استفاده
- `📱 محصولات` - مشاهده محصولات
- `📂 دسته‌بندی‌ها` - مشاهده دسته‌بندی‌ها
- `🛒 سبد خرید` - مشاهده سبد خرید
- `📋 سفارشات من` - مشاهده سفارشات
- `📞 پشتیبانی` - اطلاعات تماس

## 🐛 عیب‌یابی

### مشکلات رایج

1. **خطای 400 در Telegram API:**
   - بررسی کنید توکن ربات صحیح باشد
   - مطمئن شوید ربات فعال است

2. **مشکل اتصال MongoDB:**
   - اطمینان حاصل کنید MongoDB در حال اجرا است
   - connection string را بررسی کنید

3. **مشکل Webhook:**
   - SSL certificate معتبر داشته باشید
   - webhook URL در دسترس باشد
   - secret token درست تنظیم شده باشد

### لاگ‌ها

لاگ‌های سیستم در کنسول نمایش داده می‌شوند. برای debugging بیشتر، LogLevel را روی Debug تنظیم کنید:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## 📁 ساختار پروژه

```
ShopBot/
├── src/
│   ├── ShopBot.API/              # لایه API
│   ├── ShopBot.Core/             # اجزای اصلی و interfaces
│   ├── ShopBot.Infrastructure/   # پیاده‌سازی Data Access
│   ├── ShopBot.Features/         # منطق کسب‌وکار
│   └── ShopBot.Contracts/        # DTOها و قراردادها
├── tests/                        # تست‌ها
├── docker-compose.yml            # Docker configuration
└── README.md                     # این فایل
```

## 🔐 امنیت

- توکن ربات را هیچ‌گاه در کد قرار ندهید
- از environment variables استفاده کنید
- Secret token برای webhook تنظیم کنید
- اتصال SSL برای production استفاده کنید

## 📞 پشتیبانی

اگر مشکلی داشتید:

1. لاگ‌ها را بررسی کنید
2. Configuration را دوباره چک کنید
3. از Swagger UI برای تست API استفاده کنید
4. مطمئن شوید تمام سرویس‌ها (MongoDB, Redis) در حال اجرا هستند

## 📝 یادداشت‌های توسعه

- پروژه از Clean Architecture استفاده می‌کند
- CQRS pattern پیاده‌سازی شده
- MediatR برای handling commands/queries
- Repository pattern برای data access
- Entity Framework Core برای ORM


