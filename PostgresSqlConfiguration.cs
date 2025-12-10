namespace API_Base_Dato
{
    public class PostgresSqlConfiguration
    {
        private readonly string _connectionString;

        public PostgresSqlConfiguration(string connectionString)
            => _connectionString = connectionString;

        public string GetConnetion ()
            => _connectionString;
    }
}
