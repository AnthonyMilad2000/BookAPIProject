using BookAPIProject.DTOs.Request;
using BookAPIProject.DTOs.Response;
using BookAPIProject.Models;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookAPIProject.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<ApplicationUserOTP> _applicationUserOTPRepository;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, IRepository<ApplicationUserOTP> applicationUserOTPRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _applicationUserOTPRepository = applicationUserOTPRepository;
        }

        [HttpPost("Register")]
        //[Route("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            var user = new ApplicationUser()
            {
                Name = registerRequest.Name,
                Email = registerRequest.Email,
                UserName = registerRequest.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!result.Succeeded)
            {
                //ModelStateDictionary keyValuePairs = new();

                //foreach (var item in result.Errors)
                //{
                //    keyValuePairs.AddModelError(string.Empty, item.Code);
                //}

                //return BadRequest(keyValuePairs);
                return BadRequest(result.Errors);
            }

            // Send Mail Confirmation
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", token = token, user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(registerRequest.Email
                , "Book Api Project - Confirm Your Email!"
                , $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a></h1>");

            // Add User To Role
            await _userManager.AddToRoleAsync(user!, SD.CUSTOMER_ROLE);

            return CreatedAtAction("Login", new
            {
                success_notification = "Send Email Successfully"
            });

            //return Ok(new
            //{
            //    msg = "Send Email Successfully"
            //});
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "User Not Found"
                });
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid Data",
                    Description = "Invalid Or Expired Token"
                });
            else
                return Ok(new
                {
                    success_notification = "Confirmed Successfully"
                });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByNameAsync(loginRequest.UserNameOREmail) ?? await _userManager.FindByEmailAsync(loginRequest.UserNameOREmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, lockoutOnFailure: true);


           

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                    return BadRequest(new ErrorModel
                    {
                        Code = "Too many attempts",
                        Description = "Too many attempts, try again after 5 min"
                    });

                else if (result.IsNotAllowed)
                    return BadRequest(new ErrorModel
                    {
                        Code = "Confirm Your Email",
                        Description = "Please Confirm Your Email First!!"
                    });
                else
                    return BadRequest(new ErrorModel
                    {
                        Code = "User Not Found",
                        Description = "Invalid User Name / Email OR Password"
                    });
            }
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new[]
            {
                new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Role,String.Join(",", roles)),

            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("DncX9Rmsv4KOIiRo81jQc15zVp9FHiNJ"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://localhost:7053",
                audience: "https://localhost:7053",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            
            return Ok(new
            {
                success_notifaction = "Login Successfully",
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest resendEmailConfirmationRequest)
        {
            var user = await _userManager.FindByNameAsync(resendEmailConfirmationRequest.UserNameOREmail) ?? await _userManager.FindByEmailAsync(resendEmailConfirmationRequest.UserNameOREmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            if (user.EmailConfirmed)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Already Confirmed!!!",
                    Description = "Already Confirmed!!!"
                });
            }

            // Send Mail Confirmation
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", token = token, user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email!
                , "Ecommerce 518 - Resend Confirm Your Email!"
                , $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a></h1>");

            return CreatedAtAction("Login", new
            {
                success_notification = "Send Email Successfully"
            });
        }

        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest, CancellationToken cancellationToken)
        {

            var user = await _userManager.FindByNameAsync(forgetPasswordRequest.UserNameOREmail) ?? await _userManager.FindByEmailAsync(forgetPasswordRequest.UserNameOREmail);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            var otp = new Random().Next(1000, 9999).ToString();

            var userOTPs = await _applicationUserOTPRepository.GetAsync(e => e.ApplicationUserId == user.Id);

            var totalCount = userOTPs.Count(e => (DateTime.UtcNow - e.CreateAt).TotalHours < 24);

            if (totalCount > 5)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Too Many Attempts",
                    Description = "Pleas Try Again Later. Too Many Attempts"
                });
            }
            else
            {
                await _applicationUserOTPRepository.CreateAsync(new()
                {
                    ApplicationUserId = user.Id,
                    CreateAt = DateTime.UtcNow,
                    IsValid = true,
                    Id = Guid.NewGuid().ToString(),
                    OTP = otp,
                    ValidTo = DateTime.UtcNow.AddMinutes(30)
                }, cancellationToken: cancellationToken);
                await _applicationUserOTPRepository.CommitAsync(cancellationToken);

                await _emailSender.SendEmailAsync(user.Email!
                    , "Ecommerce 518 - Forget Password!"
                    , $"<h1>Use this OTP: {otp} To Validate Your Account. Don't share it.</h1>");
            }

            return CreatedAtAction(nameof(ValidateOTP), new { userId = user.Id }, new
            {
                success_notifaction = "Send OTP Your Email"
            });
        }

        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(ValidateOTPRequest validateOTPRequest)
        {
            var validOTP = await _applicationUserOTPRepository.GetOneAsync(e => e.ApplicationUserId == validateOTPRequest.UserId && e.IsValid && e.ValidTo > DateTime.UtcNow);

            if (validOTP is null)
            {
                return BadRequest(new ErrorModel
                {
                    Code = "Invalid OTP",
                    Description = "Invalid OTP"
                });
            }

            return CreatedAtAction(nameof(NewPassword), new { userId = validateOTPRequest.UserId }, new
            {
                success_notifaction = "Valid OTP"
            });
        }

        [HttpPost("NewPassword")]
        public async Task<IActionResult> NewPassword(NewPasswordRequest newPasswordRequest)
        {
            var user = await _userManager.FindByIdAsync(newPasswordRequest.UserId);

            if (user is null)
            {
                return NotFound(new ErrorModel
                {
                    Code = "User Not Found",
                    Description = "Invalid User Name / Email OR Password"
                });
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _userManager.ResetPasswordAsync(user, token, newPasswordRequest.Password);

            return CreatedAtAction("Login", new
            {
                success_notification = "Change Password Successfully"
            });
        }
    }
}
