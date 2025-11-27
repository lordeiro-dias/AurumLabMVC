using AurumLab.Data;
using AurumLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace AurumLab.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            //* Valida se existe login realizado
            if(HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.IdUsuario == usuarioId);

            //* ITPOS DISPOSITIVO - JOIN + Dispositivo
            //* consultar a tabela dispositivos atraves da ViewModel

            //*SELECT * FROM Dispositivos
            var dispositivosPorTipo = _context.Dispositivos
            .Join(
                _context.TipoDispositivos, //* JOIN TipoDispositivos
                d => d.IdTipoDispositivo, //* ON dispositivo.IdTipoDispositivo
                td => td.IdTipoDispositivo, //* = tipoDispositivo.IdTipoDispositivo
                (d, td) => new {d, td.Nome}

                //* para cada par encontrado - um dispositivo e seu tipoDispositivo correspondete - monta um objeto:
                //* dispositivo -> objeto completo
                //* nome -> o nome do tipo do dispositivo
                //*{
                //*     dispositivo = {objeto Dipositivo inteiro}
                //*     Nome = "Sensor" (exemplo)
                //*}
            )
            .GroupBy(item => item.Nome) //* Agrupa dispositivos por nome do tipo
            .Select(grupo => new ItemAgrupado //* Cria a lista de item agrupado para retornar somente nome e quantidade
            {
                Nome = grupo.Key, //* grupo.Key retorna o nome do Tipo
                Quantidade = grupo.Count() //* Count() = retorna quantidade de dispositivos daquele tipo
            })
            .ToList(); //* Executa a consulta no banco e transforma em lista

            //* Lista de locais

            var locais = _context.LocalDispositivos
            .OrderBy(local => local.Nome)
            .ToList(); //* Buscar os locais cadastrados e ordenar pelo nome 

            //* VIEWMODEL 
            //* Cria a ViewModel com todas as informações que a página precisa

            DashboardViewModel viewModel = new DashboardViewModel
            {
                //* Se usuario não for nulo, pegue NomeUsuario(que está no banco)
                //* ?? "Usuário" -> senão, se for nulo, retorne "Usuário" como nome padrão
                NomeUsuario = usuario?.NomeUsuario ?? "Usuario",
                FotoUsuario = "/assets/img/img-perfil.png",
                TotalDispositivos = _context.Dispositivos.Count(),
                TotalAtivos = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Operando"),
                TotalEmManutencao = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Em manutenção"),
                TotalInoperantes = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Inoperante"),
                DispositivosPorTipo = dispositivosPorTipo,
                Locais = locais
            };

            return View(viewModel);
        }
    }
}