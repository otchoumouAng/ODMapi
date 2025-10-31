using System;
using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using odm_api.Helpers;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repository;

        public UserController(UserRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            if (loginRequest == null || string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Nom d'utilisateur et mot de passe requis.");
            }

            try
            {
                // Étape 1: Hacher le mot de passe fourni
                var hashedPassword = PasswordHelper.HashPassword(loginRequest.Password);

                // Étape 2: Appeler la procédure de validation
                var authResult = _repository.AuthenticateUser(loginRequest.Username, hashedPassword);

                // Si la validation échoue (mauvais mdp, etc.), authResult sera null
                if (authResult == null || !authResult.IsAuthenticate)
                {
                    return Unauthorized("Nom d'utilisateur ou mot de passe incorrect.");
                }

                // Étape 3: Si la validation réussit, récupérer le profil complet
                var userProfile = _repository.GetUserByUsername(loginRequest.Username);

                if (userProfile == null)
                {
                    // Cas improbable mais sécuritaire
                    return NotFound("Utilisateur authentifié mais profil non trouvé.");
                }

                return Ok(userProfile);
            }
            catch (Exception ex)
            {
                // La SP retourne -1 avec un message d'erreur clair
                return Unauthorized(ex.Message);
            }
        }
        
        [HttpGet("hash/{password}")]
        public IActionResult GetHashedPassword(string password)
        {
            var hashedPassword = PasswordHelper.HashPassword(password);
            return Ok(hashedPassword);
        }
    }
}