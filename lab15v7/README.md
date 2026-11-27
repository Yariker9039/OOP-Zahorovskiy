# lab15v7 — Лабораторна робота №9

**Тема:** `HashSet` / `Queue` / `Stack`: практичні сценарії
**Варіант 7:** Система підписок

## Яку підзадачу виконує кожна колекція

| Колекція | Підзадача | Основні операції в демонстрації |
|---|---|---|
| `HashSet<string>` | **Унікальні підписники (email)**: дублікати (і з іншим регістром) не додаються | `Add`, `Contains`, `Remove`, `UnionWith`, `IntersectWith`, `ExceptWith` |
| `Queue<EmailMessage>` | **Черга email для розсилки**: листи відправляються в порядку додавання (FIFO) | `Enqueue`, `Peek`, `Dequeue` |
| `Stack<MailingRecord>` | **Історія розсилок**: остання відправка зверху стека (LIFO) | `Push`, `Peek`, `Pop`, обхід від вершини до дна |

Усю логіку зібрано в класі `SubscriptionManager`. Кожен успішно надісланий лист із черги потрапляє в історію (`Dequeue` → `Push`).

Окремий розділ програми порівнює продуктивність: `List.Contains` проти `HashSet.Contains` (O(n) проти O(1)) та `List.RemoveAt(0)` проти `Queue.Dequeue()`.

## Запуск

```bash
dotnet run --project lab15v7
```

## Приклад виводу (фрагмент; часи в розділі 4 залежать від комп’ютера)

```
=== 1. HashSet<string>: унікальні підписники (email) ===
Додавання (Add повертає false для дубліката):
  olena@mail.com   -> додано
  andriy@mail.com  -> додано
  maria@mail.com   -> додано
  Olena@Mail.com   -> дублікат, ігноровано
  andriy@mail.com  -> дублікат, ігноровано
  ihor@mail.com    -> додано
Унікальних підписників: 4
Перевірка наявності (Contains, без урахування регістру):
  MARIA@mail.com -> так
  petro@mail.com -> ні
Видалення (Remove):
  maria@mail.com -> видалено
  maria@mail.com -> не знайдено
Додано sofia@mail.com і taras@mail.com.
  not-an-email -> відхилено: некоректний формат email
Поточні підписники (5): andriy@mail.com, ihor@mail.com, olena@mail.com, sofia@mail.com, taras@mail.com
Підписники іншої розсилки: bohdan@mail.com, ihor@mail.com, kateryna@mail.com, sofia@mail.com
  UnionWith (об’єднання):  andriy@mail.com, bohdan@mail.com, ihor@mail.com, kateryna@mail.com, olena@mail.com, sofia@mail.com, taras@mail.com
  IntersectWith (перетин): ihor@mail.com, sofia@mail.com
  ExceptWith (різниця):    andriy@mail.com, olena@mail.com, taras@mail.com

=== 2. Queue<EmailMessage>: черга розсилки (FIFO) ===
Листів у черзі: 6
Peek (не видаляє): наступним піде лист для andriy@mail.com
Листів у черзі після Peek: 6
Обробка черги (Dequeue):
  надіслано -> andriy@mail.com  | Новини тижня
  надіслано -> ihor@mail.com    | Новини тижня
  надіслано -> olena@mail.com   | Новини тижня
  надіслано -> sofia@mail.com   | Новини тижня
  надіслано -> taras@mail.com   | Новини тижня
  надіслано -> taras@mail.com   | Вітаємо у розсилці!
Листів у черзі після обробки: 0
Привітальний лист для taras@mail.com потрапив у кінець черги — це FIFO.

=== 3. Stack<MailingRecord>: історія розсилок (LIFO) ===
Записів в історії: 6
Peek (вершина стека): #6 -> taras@mail.com | Вітаємо у розсилці!
Вміст історії від вершини до дна (порядок LIFO):
  #6 taras@mail.com   | Вітаємо у розсилці!
  #5 taras@mail.com   | Новини тижня
  #4 sofia@mail.com   | Новини тижня
  #3 olena@mail.com   | Новини тижня
  #2 ihor@mail.com    | Новини тижня
  #1 andriy@mail.com  | Новини тижня
Скасування двох останніх записів (Pop):
  видалено #6 (taras@mail.com)
  видалено #5 (taras@mail.com)
Нова вершина: #4; записів лишилось: 4
Листи надсилали в порядку #1 → #6 (Queue), а історію читаємо у зворотному порядку: #6 → #1 (Stack).
```

## Відповіді на контрольні запитання

1. **`List<T>` та `HashSet<T>`.** `List<T>` зберігає елементи в порядку додавання, допускає дублікати, дає доступ за індексом, але `Contains` перебирає елементи — O(n). `HashSet<T>` зберігає лише унікальні елементи без гарантованого порядку й індексів; `Add`, `Remove`, `Contains` працюють у середньому за O(1). Також має операції над множинами (`UnionWith`, `IntersectWith`, `ExceptWith`).
2. **Коли `Queue<T>` замість `List<T>`?** Коли дані обробляються в порядку надходження (FIFO): черги завдань, листів, подій, обхід у ширину (BFS). Видалення з початку `List` (`RemoveAt(0)`) зсуває всі елементи — O(n), а `Queue.Dequeue()` — O(1). Це видно в розділі 4 демонстрації.
3. **Приклад задачі для `Stack<T>`.** Скасування дій (Undo), кнопка «Назад» у браузері, перевірка парності дужок у виразі, стек викликів функцій, обхід дерева в глибину (DFS). У лабораторній — історія розсилок.
4. **Складність `Contains()` для `HashSet<T>`.** У середньому O(1): за `GetHashCode()` елемент одразу потрапляє у потрібний «кошик» хеш-таблиці, і порівнюється лише кілька елементів. У найгіршому випадку (багато колізій) — O(n).
5. **Чому FIFO та LIFO?** `Queue` — *First In, First Out*: перший доданий елемент виходить першим, як черга в касу. `Stack` — *Last In, First Out*: останній доданий лежить зверху й виходить першим, як стопка тарілок.
