using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace ivashchenko
{
    internal class IvashchenkoEntities1 : DbContext, IDisposable
    {
        public new void Dispose() 
        {
            base.Dispose();
        }
        


        public override async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
    }
}