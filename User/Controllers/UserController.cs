using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Reflection.Metadata.Ecma335;
using User.application.AutoMapper;
using User.application.DTOs;
using User.Domain.Entities;
using User.Infrastructure;
using UserEntity = User.Domain.Entities.User;


namespace User.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;

        public UserController(AppDbContext DbContext, IMapper mapper)
        {
            dbContext = DbContext;
            this.mapper = mapper;
        }

        [HttpGet]

        public IActionResult GetUsers()
        {
            var userList = dbContext.Users;

            var userDtoList = new List<UserDto>();

            foreach (var user in userList)
            {
                var dto = new UserDto();

                //dto.Id = user.Id;
                //dto.Name = user.Name;
                //dto.Email = user.Email;
                //dto.Password = user.Password;
                //dto.Mobile = user.Phone;
                //dto.Address = user.Address;

                dto = mapper.Map(user, dto);
                //dto = mapper.Map<UserDto>(user);
                userDtoList.Add(dto);
            }        

            return Ok(userDtoList);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserByID(int id)
        {
            var user = dbContext.Users.FirstOrDefault(e => e.Id == id);

            if (user == null)
            {
                return NotFound("User Not Found");
            }

            var dto = new UserDto();

            //dto.Id = user.Id;
            //dto.Name = user.Name;
            //dto.Email = user.Email;
            //dto.Password = user.Password;
            //dto.Mobile = user.Phone;
            //dto.Address = user.Address;

            dto = mapper.Map(user, dto);
            return Ok(dto);
        }

        [HttpPost]

        public IActionResult Post([FromBody]UserDto Dto)
        {
            var user = new UserEntity();

            //user.Name = Dto.Name;
            //user.Email = Dto.Email;
            //user.Password = Dto.Password;
            //user.Phone = Dto.Mobile;
            //user.Address = Dto.Address;

            //user = mapper.Map(Dto, user);
            user = mapper.Map<UserEntity>(Dto);
            dbContext.Users.Add(user);
            dbContext.SaveChanges();

            return Ok(user);
        }

        [HttpPut()]
        public IActionResult UpdateUser([FromBody] UserDto dto)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == dto.Id);

            if (user == null)
            {
                return NotFound();
            }

            //user.Name = dto.Name;
            //user.Email = dto.Email;
            //user.Password = dto.Password;
            //user.Phone = dto.Mobile;
            //user.Address = dto.Address;

            //user = mapper.Map<UserEntity>(dto);
            user = mapper.Map(dto, user);
            //dbContext.Users.Update(user);
            dbContext.SaveChanges();

            return Ok(user);
        }

        [HttpPut("{id}")]

        public IActionResult Put(int id, [FromBody] UserDto Dto)
        {
            var user = dbContext.Users.FirstOrDefault(e => e.Id == id);

            //user.Id = Dto.Id;
            //user.Name = Dto.Name;
            //user.Email = Dto.Email;
            //user.Password = Dto.Password;
            //user.Phone = Dto.Mobile;
            //user.Address = Dto.Address;

            //user = mapper.Map(Dto, user);
            user = mapper.Map<UserEntity>(Dto);
            dbContext.Users.Update(user);
            dbContext.SaveChanges();

            return Ok(user);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();

            return Ok();
        }

        [HttpPost("login")]

        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = dbContext.Users.FirstOrDefault(
                u => u.Name == dto.UserName && u.Password == dto.Password);

            if (user == null)
            {
                return Unauthorized();
            }

            var userDto = mapper.Map<UserDto>(user);

            return Ok(userDto);
        }

    }


}
