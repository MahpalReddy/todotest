using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Infrastucture.Persistance.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
