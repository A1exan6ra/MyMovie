// 1. СНАЧАЛА глобальные using (с префиксом global)
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;

global using BCrypt.Net;

global using MyMovie.Common.Models;
global using MyMovie.Common.DTOs;
global using MyMovie.Common.Enums;
global using MyMovie.Common.Interfaces;
global using MyMovie.Common.Constants;

global using MyMovie.DataAccess.Database;
global using MyMovie.DataAccess.Repositories.Interfaces;
global using MyMovie.DataAccess.Repositories.Implementations;

// 2. ПОТОМ обычные using (БЕЗ префикса global) - если нужны
