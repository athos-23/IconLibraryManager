using System.Collections.Generic;

namespace IconLibraryManager.Models
{
    public class LibraryModel
    {
        public string Name { get; set; } = "Raccolta Principale";
        public string Description { get; set; } = "Libreria di icone predefinita.";
        public List<IconItem> Icons { get; set; } = new();
    }
}