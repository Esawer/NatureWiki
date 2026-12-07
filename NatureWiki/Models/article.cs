using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace edziennik.Models
{

    public enum ArticleType
    {
        HOW_TO,
        PLANTS,
        EXPLAINER,
        EVENTS
    }

    public class Article
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public string headline { get; set; } = "";
        public ArticleType type { get; set; } = ArticleType.PLANTS;
        public string lead { get; set; } = "";
        public string content { get; set; } = "";
        public string photo { get; set; } = "";

    }
}
