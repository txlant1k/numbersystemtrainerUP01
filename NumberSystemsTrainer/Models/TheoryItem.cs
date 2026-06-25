using System.Collections.Generic;

namespace NumberSystemsTrainer.Models
{
    /// <summary>
    /// Представляет теоретический материал по теме систем счисления.
    /// Содержит заголовок, описание, основной контент и связанные изображения.
    /// </summary>
    public class TheoryItem
    {
        /// <summary>Уникальный идентификатор темы</summary>
        public int Id { get; set; }

        /// <summary>Название темы (отображается в списке и как заголовок)</summary>
        public string Title { get; set; }

        /// <summary>Краткое описание темы для предварительного просмотра</summary>
        public string Description { get; set; }

        /// <summary>Основной текст теории с поддержкой маркеров изображений [IMAGE:filename]</summary>
        public string Content { get; set; }

        /// <summary>Целевая система счисления (например, "binary", "hex" и т.д.)</summary>
        public string TargetSystem { get; set; }

        /// <summary>Список имен файлов изображений, используемых в теме</summary>
        public List<string> ImageName { get; set; } = new List<string>();
    }
}