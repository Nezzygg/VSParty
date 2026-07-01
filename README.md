VS Party - Vintage Story Mod

Коротко
- Название: VS Party
- Автор: Nezzych
- Совместимость: Vintage Story 1.22.3

Сборка
- Открыть решение VSParty/VSParty.slnx в Visual Studio 2022/2026.
- Проект целится в .NET 10 (net10.0). Сборка через GUI (Build -> Build Solution).

Установка
- После сборки DLL окажется в папке bin/Debug/Mods/mod (или соответствующая конфигурация).
- Скопируйте содержимое папки мод в папку Mods вашего мира или сервера Vintage Story.

Описание архитектуры
- Domain: модели Guild, Party, Role, Member.
- Server: GuildManager, PartyManager — хранение и логика CRUD.
- Client/UI: заглушка UI для списка гильдий.
- Networking: регистрация сетевых обработчиков (скелет).
- Persistence: скелет сохранения/загрузки данных (подключить API world save позже).

Дальше
- Реализовать сериализацию состояния модификации в world save через API Vintage Story.
- Реализовать сетевые пакеты и обработчики (сервер/клиент) для полного синхрона.
- Реализовать UI на клиенте через ICoreClientAPI.Gui.
