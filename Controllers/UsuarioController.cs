using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;
using WebApplication3.Repositorio;

namespace WebApplication3.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly iUsuarioRepositorio _usuarioRepositorio;
        public UsuarioController(iUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio; 
        }
        public IActionResult Index()
        {
            List<UsuarioModel> usuarios= _usuarioRepositorio.BuscarTodos();
            return View(usuarios);
            
        }
        public IActionResult Criar()    
        {
            return View();
        }
        public IActionResult Excluir(int id)
        {
            UsuarioModel contato = _usuarioRepositorio.ListarPorId(id);
            return View(contato);
        }

        public IActionResult Apagar(int id)
        {
            _usuarioRepositorio.Apagar(id);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            UsuarioModel usuario = _usuarioRepositorio.ListarPorId(id);
            return View(usuario);
        }

        [HttpPost]
        public IActionResult Editar(UsuarioSemSenhaModel usuarioSemSenha)
        {
            UsuarioModel usuario = null;

            if (ModelState.IsValid)
            {
                usuario = new UsuarioModel()
                {
                    Id = usuarioSemSenha.Id,
                    Nome = usuarioSemSenha.Nome,
                    Login = usuarioSemSenha.Login,
                    Email = usuarioSemSenha.Email,
                    Perfil = usuarioSemSenha.Perfil
                };

                usuario = _usuarioRepositorio.Atualizar(usuarioSemSenha);
                return RedirectToAction("Index");
            }

            return View(contato);
        }

        [HttpPost]
        public IActionResult Criar(UsuarioModel usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    usuario = _usuarioRepositorio.Adicionar(usuario);
                    TempData["MensagemSucesso"] = "Usuário cadastrado com sucesso!";
                    return RedirectToAction("Index");
                }

                return View(usuario);

            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Não foi possível cadastrar o usuário\nErro:{erro.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
