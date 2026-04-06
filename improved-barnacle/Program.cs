using System;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("--- Завдання 1: GreetAsync ---");
        await GreetAsync("Олексію");

        Console.WriteLine("\n--- Завдання 2: AddAsync ---");
        int sum = await AddAsync(10, 15);
        Console.WriteLine($"Сума: {sum}");

        Console.WriteLine("\n--- Завдання 3: Послідовно ---");
        await RunSequentially();

        Console.WriteLine("\n--- Завдання 4: Паралельно (WhenAll) ---");
        await RunParallel();

        Console.WriteLine("\n--- Завдання 5: WhenAny (Перший сервер) ---");
        await GetFirstResponse();

        Console.WriteLine("\n--- Завдання 8: Таймаут через WhenAny ---");
        await OperationWithTimeout();
    }

    //1.Простий Task
    //Напиши метод GreetAsync(string name), який чекає 1 секунду і виводить «Привіт, {name}!». Виклич його з Main і дочекайся результату.

    static async Task GreetAsync(string name)
    {
        await Task.Delay(1000);
        Console.WriteLine($"Привіт, {name}!");
    }

    //2. Task з результатом
    //Напиши метод AddAsync(int a, int b), який чекає 500 мс і повертає суму. Виведи результат у консоль.

    static async Task<int> AddAsync(int a, int b)
    {
        await Task.Delay(500);
        return a + b;
    }

    // 3 & 4. методи завантаження
    static async Task<string> LoadUserAsync() { await Task.Delay(1000); return "Користувач"; }
    static async Task<string> LoadOrdersAsync() { await Task.Delay(1500); return "Замовлення"; }
    static async Task<string> LoadSettingsAsync() { await Task.Delay(500); return "Налаштування"; }

    //3. Кілька Task послідовно
    //Напиши три методи: LoadUserAsync(), LoadOrdersAsync(), LoadSettingsAsync() — кожен чекає різний час і повертає рядок з назвою. Виклич їх послідовно і виміряй час через Stopwatch.

    static async Task RunSequentially()
    {
        var sw = Stopwatch.StartNew();
        var user = await LoadUserAsync();
        var orders = await LoadOrdersAsync();
        var settings = await LoadSettingsAsync();
        sw.Stop();
        Console.WriteLine($"Результати: {user}, {orders}, {settings}. Час: {sw.ElapsedMilliseconds} мс");
    }

    //4. WhenAll
    //Візьми ті ж три методи із завдання 3, але запусти їх паралельно через Task.WhenAll. Порівняй час із завданням 3 і поясни різницю.

    static async Task RunParallel()
    {
        var sw = Stopwatch.StartNew();
        var t1 = LoadUserAsync();
        var t2 = LoadOrdersAsync();
        var t3 = LoadSettingsAsync();

        string[] results = await Task.WhenAll(t1, t2, t3);
        sw.Stop();

        Console.WriteLine($"Результати: {string.Join(", ", results)}. Час: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine("> Пояснення: Час дорівнює найдовшому завданню (~1500 мс), а не сумі всіх, бо вони йшли паралельно.");
    }

    //5. WhenAny
    //Створи три методи ServerAsync(string name, int ms), що імітують запит до сервера. Запусти всі три і виведи ім'я того, хто відповів першим.

    static async Task ServerAsync(string name, int ms)
    {
        await Task.Delay(ms);
        Console.WriteLine($"Сервер {name} відповів через {ms} мс");
    }

    static async Task GetFirstResponse()
    {
        var s1 = ServerAsync("Київ", 2000);
        var s2 = ServerAsync("Львів", 1000);
        var s3 = ServerAsync("Одеса", 1500);

        var firstFinished = await Task.WhenAny(s1, s2, s3);
        Console.WriteLine("Перша відповідь отримана!");
    }

    //8. Таймаут через WhenAny
    //Напиши метод SlowOperationAsync(), який виконується 5 секунд. Оберни його виклик так, щоб якщо операція не завершилася за 2 секунди — виводилося «Таймаут!»,
    //інакше «Встигли!». Використовуй Task.WhenAny і Task.Delay.

    static async Task SlowOperationAsync() => await Task.Delay(5000);

    static async Task OperationWithTimeout()
    {
        var operationTask = SlowOperationAsync();
        var delayTask = Task.Delay(2000);

        var completedTask = await Task.WhenAny(operationTask, delayTask);

        if (completedTask == operationTask)
            Console.WriteLine("Встигли!");
        else
            Console.WriteLine("Таймаут!");
    }
}