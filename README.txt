SPT Online Experience 0.1.0 alpha | SPT 5.0 | одиночный ЧВК

Закрой игру. Скопируй папку BepInEx из архива в корень SPT с объединением папок.
Итоговый путь BepInEx/plugins/OnlineExperience.dll. Серверная часть не нужна.
Source содержит исходник и тест, устанавливать их не нужно.
Удаление — закрой игру и удали DLL.

Внимание! Сразу после установки урон включён. Возможна потеря снаряжения.
До рейда открой F12 → SPT Online Experience через Configuration Manager.
Или после первого запуска закрой клиент и измени BepInEx/config/stepin.onlineexperience.cfg.

Enabled — выключение отменяет ожидающий выстрел в рейде.
Dry run — только запись в BepInEx/LogOutput.log. По умолчанию false.
Spawn chance — 2% на пятой секунде игрового таймера.
Raid chance — ещё 5% в случайный момент между Earliest second (120)
и Latest second (1200). Если вышел раньше, выстрела не будет.
Один выбор на рейд. Сумма ограничена 100%, приоритет у Spawn chance.
Сценарий имитирует один прямой урон Bullet в Head/Eyes, минуя баллистику.
Нет физической пули, отдельного противника, ника и звука оружия.
Модификаторы здоровья могут повлиять на исход. Fika не поддерживается,
есть проверка на типы Fika. Не устанавливай в кооперативную сборку.

Проверка без урона — в меню включи Dry run, поставь Spawn chance на 100.
Зайди за ЧВК, подожди 6 секунд, найди в логе Dry run: Head, Eyes.
Для второго сценария поставь шансы 0 и 100, обе границы на 15.
После проверки верни значения 2, 5, 120, 1200 и выключи Dry run.
При ошибке сохрани LogOutput.log. В самой игре сборка не проверена.

Сборка из Source в командной строке разработчика Visual Studio из корня SPT
csc /target:library /out:OnlineExperience.dll /reference:BepInEx/core/BepInEx.dll /reference:EscapeFromTarkov_Data/Managed/UnityEngine.dll /reference:EscapeFromTarkov_Data/Managed/UnityEngine.CoreModule.dll Experience.cs
Сначала положи Experience.cs в корень. Для теста скомпилируй Test.cs со ссылками
на созданную DLL, BepInEx и UnityEngine. Тест проверяет выбор события и имитацию вызова урона.
