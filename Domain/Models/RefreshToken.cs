using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhereb2.Models
{
    public class RefreshToken
    {
        [Key]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        public string Token { get; set; } = "";
        public DateTime Expired { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public bool isRevoked { get; set; }
        public string UserId { get; set; } = "";
        public bool IsExpired => DateTime.Now >= Expired;
        public bool IsActive => !isRevoked && !IsExpired;
    }
}
