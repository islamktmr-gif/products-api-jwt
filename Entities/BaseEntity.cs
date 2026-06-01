using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface IEntity<TKey>
    {
        public TKey Id { get; set; }
    }

    public class BaseEntity<TKey> : IEntity<TKey>
    {
        public TKey Id { get ; set ; }
    }
}
