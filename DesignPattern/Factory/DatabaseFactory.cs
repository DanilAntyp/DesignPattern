namespace DesignPattern.Factory
{
    public static class DatabaseFactory
    {
        public static IDatabase CreateDatabase(DatabaseType type)
        {
            switch (type)
            {
                case DatabaseType.SqlServer:
                    return new OracleDatabase();
                case DatabaseType.Oracle:
                    return new OracleDatabase();
                default:
                    throw new ArgumentException("Invalid db type");
            }
        }
    }
}
