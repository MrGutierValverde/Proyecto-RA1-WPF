using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfProyectoEvaluacion1.clases
{
    public static class AppStorage
    {
        public static string AuthToken { get; set; }
        public static string PersistenceType { get; set; } =
            "https://localhost:7000/api/MonsterDAOsql";
    }

}
