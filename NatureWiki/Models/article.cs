using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace NatureWiki.Models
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



        public static string GetArticleTypeName(ArticleType type)
        {
            return type switch
            {
                ArticleType.HOW_TO => "Poradnik",
                ArticleType.PLANTS => "Rośliny",
                ArticleType.EXPLAINER => "Wyjaśnienie",
                ArticleType.EVENTS => "Wydarzenia",
                _ => "Nieznany typ artykułu"
            };
        }
    
        public string TypeName => GetArticleTypeName(type);
    }
}
