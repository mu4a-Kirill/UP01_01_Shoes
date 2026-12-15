namespace UP02_01_Shoes
{
    /// <summary>
    /// Хранит сведения о пользователе текущего сеанса.
    /// </summary>
    public static class UserInfo
    {
        /// <summary>
        /// Текущий пользователь.
        /// </summary>
        public static User curUser { get; set; }

        /// <summary>
        /// Признак успешной авторизации.
        /// </summary>
        public static bool isAuth { get; set; }

        /// <summary>
        /// Признак администратора.
        /// </summary>
        public static bool IsAdmin => isAuth && curUser != null && curUser.RoleID == 1;

        /// <summary>
        /// Признак менеджера.
        /// </summary>
        public static bool IsManager => isAuth && curUser != null && curUser.RoleID == 2;

        /// <summary>
        /// Признак менеджера или администратора.
        /// </summary>
        public static bool IsManagerOrAdmin => IsAdmin || IsManager;
    }
}
