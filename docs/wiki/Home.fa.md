# راهنمای STC LocalAI Studio

[English](Home.md) · [Русский](Home.ru.md)

**هوش مصنوعی شما؛ سخت‌افزار شما؛ داده‌های شما. بدون نیاز به ابر.**

STC LocalAI Studio یک محیط محلی برای کار با مدل‌های زبانی است که با Angular، ASP.NET Core، SQLite، C++20 و موتور اجرای محلی Ollama ساخته شده است.

## نقشه راهنما

- [شروع سریع](Quick-Start)
- [معماری سامانه](Architecture)
- [مدیریت مدل‌ها](Model-Management)
- [مرجع API](API-Reference)
- [داده و حریم خصوصی](Data-and-Privacy)
- [راهنمای امنیت](Security-Guide)
- [عیب‌یابی](Troubleshooting)
- [نقشه راه](Roadmap)

## معماری در یک نگاه

- رابط کاربری: Angular و TypeScript
- سرویس API: ASP.NET Core و .NET 10
- ذخیره‌سازی مکالمات: SQLite و EF Core
- اجرای مدل: Ollama روی سیستم محلی
- ابزار بومی: C++20 برای اطلاعات پایه سیستم

**نکته مهم:** این پروژه در مرحله توسعه اولیه است. در نسخه فعلی، اجرای مدل به Ollama واگذار می‌شود؛ پروژه هنوز موتور استنتاج مستقل یا بسته نصب نهایی ارائه نمی‌کند.

پس از نصب وابستگی‌ها و دریافت مدل، گردش کار محلی برای استفاده بدون اینترنت طراحی شده است. دریافت اولیه مدل‌ها و بسته‌ها به اینترنت نیاز دارد.

[مخزن اصلی در GitHub](https://github.com/soroushtechcraft/SoroushTechCraft-LocalAI)
