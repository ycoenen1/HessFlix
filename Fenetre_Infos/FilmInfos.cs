using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fenetre_Infos
{
    public class FilmInfos
    {
        public List<FilmInfo> films { get; set; }

    }

    public class FilmInfo
    {
        public string titre { get; set; }
        public string date_de_sortie { get; set; }
        public string realisateur { get; set; }
        public string resume { get; set; }
        public List<string> acteurs { get; set; }
        public List<string> genres { get; set; }
        public string image { get; set; }
        public string chemin { get; set; } 
    }

}
