using Acme.Application.Interfaces;
using SimpleEncrypt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Infrastructure.Services
{
    public class EncryptionService : IEncryptionService
    {
        public string Encrypt(string plainText)
        {
            var enc = new SimpleEncDec();
            return enc.EncryptString(plainText);
        }
    }
}
