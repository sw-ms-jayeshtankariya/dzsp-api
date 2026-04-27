namespace component.common.model
{
    public class DbConnectionInfo
    {
        [DbColumnName("CON_KEY")]
        public string Key { get; set; }
        [DbColumnName("CON_NAME")]
        public string Name { get; set; }
        [DbColumnName("CON_DATASOURCE")]
        public string DataSource { get; set; }
        [DbColumnName("CON_SCHEMA")]
        public string Schema { get; set; }
        [DbColumnName("CON_PASSWORD")]
        public string Password { get; set; }
    }
}
