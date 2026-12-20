using System.Data.Entity;
using WpfApp3.Model;

namespace WpfApp3
{
    public class CompanyEntities : DbContext
    {
        // Конструктор использует строку подключения "CompanyEntities" из App.config
        public CompanyEntities() : base("name=CompanyEntities")
        {
        }

        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
    }
}