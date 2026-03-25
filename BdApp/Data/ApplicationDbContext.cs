using BdApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BdApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : 
        IdentityDbContext(options)
    {
        public DbSet<Promotion> TabPromotion => Set<Promotion>();
        public DbSet<Etudiant> TabEtudiant => Set<Etudiant>();
    }
    
 
 
    
    }