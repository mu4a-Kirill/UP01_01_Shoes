Служба мониторинга UP01_01_Shoes

Служба отслеживает процесс UP01_01_Shoes.exe и записывает запуск, остановку и перезапуск приложения.
Повторяющиеся сообщения каждые 5 секунд не записываются: запись создаётся только при изменении состояния.

Сборка:
1. Откройте UP01_01_Shoes.slnx в Visual Studio.
2. Соберите проект WpfAppMonitorService в конфигурации Debug или Release, платформа x64.

Установка и запуск:
1. Откройте командную строку от имени администратора.
2. Выполните команду, указав полный путь к EXE службы:
   sc create WpfAppMonitorService binPath= "C:\Users\bosss\source\repos\UP01_01_Shoes\x64\Debug\WpfAppMonitorService.exe" start= auto
3. Запустите службу:
   sc start WpfAppMonitorService

Важно: в binPath указывается путь к WpfAppMonitorService.exe, а не к папке решения или WPF-приложению.
Пробелы перед знаком = в параметрах sc обязательны, после знака = нужен пробел.

Журнал:
Файл WpfMonitorLog.txt создаётся рядом с WpfAppMonitorService.exe.

Остановка и удаление:
sc stop WpfAppMonitorService
sc delete WpfAppMonitorService
