namespace UP01_01_Shoes
{
    /// <summary>
    /// Предоставляет общий контекст базы данных для приложения.
    /// </summary>
    public static class Core
    {
        /// <summary>
        /// Контекст подключения к базе данных.
        /// </summary>
        public static UP02_01_ShoesDBEntities1 context = new UP02_01_ShoesDBEntities1();
    }
}
