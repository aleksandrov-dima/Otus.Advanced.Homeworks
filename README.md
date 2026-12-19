# Otus Advanced — домашние задания

| № | Папка | Тема |
|---|-------|------|
| 1 | [HW01.SimpleStore](HW01.SimpleStore) | Хранилище ключ-значение `SimpleStore` и парсер команд `CommandParser` на `ReadOnlySpan`, unit-тесты на xUnit |
| 2 | [HW02.TcpServer](HW02.TcpServer) | Асинхронный TCP-сервер, ArrayPool и интеграция парсера команд |
| 3 | [HW03.ThreadSafeStore](https://github.com/aleksandrov-dima/Otus.Advanced.Homeworks/tree/ff5832c3808f549d0ee5c9322d50cca40ea6411c/HW03.ThreadSafeStore) | Потокобезопасное хранилище, ReaderWriterLockSlim и статистика через Interlocked |
| 4 | [HW04.Integration](HW04.Integration) | TCP-сервер с общим хранилищем, обработка SET, GET и DELETE, интеграционные тесты |

## Запуск тестов

```bash
cd HW01.SimpleStore
dotnet test
```
