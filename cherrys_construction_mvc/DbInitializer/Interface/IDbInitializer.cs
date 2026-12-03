using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cherrys_construction_mvc.DbInitializer.Interface
{
    public interface IDbInitializer
    {
        Task InitializeAsync();
    }
}
