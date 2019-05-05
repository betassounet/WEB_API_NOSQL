using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _DAL_MongoDB
{
    public class SingleMongoDB {

        
        #region Constructeur Singleton

        protected static SingleMongoDB instance;

        protected SingleMongoDB() {

        }

        public static SingleMongoDB Instance() {
            if (instance == null)
                instance = new SingleMongoDB();
            return instance;
        }

        #endregion


        public RepMongDB TestMongoDB(ParamTestMongoDB param) {
            RepMongDB rep = new RepMongDB(){sMessage = "Test : "};

            MongoServer server = MongoServer.Create("mongodb://localhost:27017");

            var list = server.GetDatabaseNames().ToList();

            foreach (var v in list)
                rep.sMessage += "\n" + v;

            MongoDatabase db = server.GetDatabase("local");
            MongoCollection<Personne> annuaire = db.GetCollection<Personne>("annuaire");

            if (param.sAction == "Remove") {
                annuaire.RemoveAll();
            }
            if (param.sAction == "Insert") {
                var ListPersonne = new List<Personne>() {
                    new Personne() { Id = "a", Nom = "Dupond", Prenom = "Jean" },
                    new Personne() { Id = "b", Nom = "Lefebvre", Prenom = "René" },
                    new Personne() { Id = "c", Nom = "Dupond", Prenom = "Mathieu" },
                    new Personne() { Id = "d", Nom = "Dupond", Prenom = "Sergio" }
                };
                annuaire.InsertBatch(ListPersonne);
            }

            long count = annuaire.FindAll().Count();
            rep.sMessage += "\nCount : " + count.ToString();

            var query = new QueryDocument("Nom", "Dupond");
            foreach (Personne r in annuaire.FindAs<Personne>(query)) {
                rep.sMessage += "\n" + r.Nom;
            }

            return rep;
        }




    }

    public class Personne {
        public string Id;
        public string Nom;
        public string Prenom;
    }

    public class ParamTestMongoDB {
        public string sAction; 
    }

    public class RepMongDB {
        public long ExecutionTimeMs;
        public string sMessage;
    }

}
