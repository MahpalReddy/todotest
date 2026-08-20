using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Infrastucture.Persistance.Entities
{
    public class Tag : BaseAuditableEntity
    {
        public string Name { get; set; }
        public string ColorCode { get; set; }

        public ICollection<TodoItemTag> TodoItemTags { get; set; }
    
    
    }
}
