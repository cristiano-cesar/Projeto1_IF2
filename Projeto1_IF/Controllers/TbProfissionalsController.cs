
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Data;
using Projeto1_IF.Models;

[Authorize]
public class TbProfissionalsController : Controller
{
    private readonly db_IFContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TbProfissionalsController(db_IFContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: TBPROFISSIONALS
    public async Task<IActionResult> Index()    
    {
        var db_IFContext = _context.TbProfissionals.Include(t =>t.IdCidadeNavigation).Include(t =>t.IdContratoNavigation).Include(t=>t.IdTipoAcessoNavigation);
        return View(await db_IFContext.ToListAsync());
    }

    // GET: TBPROFISSIONALS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        TbProfissional? tbprofissional = await _context.TbProfissionals
            .Include(t=>t.IdCidadeNavigation)
            .Include(t => t.IdContratoNavigation)
            .Include(t => t.IdTipoAcessoNavigation)
            .FirstOrDefaultAsync(m => m.IdProfissional == id);
        if (tbprofissional == null)
        {
            return NotFound();
        }

        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Create
    public IActionResult Create()
    {
        ViewData["IdCidade"] = new SelectList(_context.TbCidades, "IdCidade", "Nome");
        ViewData["IdPlano"] = new SelectList(_context.TbPlanos, "Idplano", "Nome");
        ViewData["IdTipoAcesso"] = new SelectList(_context.TbTipoAcessos, "IdTipoAcesso", "Nome");
        return View();
    }

    // POST: TBPROFISSIONALS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdTipoProfissional,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario")] TbProfissional tbprofissional, [Bind("IdPlano")] TbContrato IdContratoNavigaton)
    //,IdCidadeNavigation,IdContratoNavigation,IdTipoAcessoNavigation,TbHoraPacienteProfissionals,TbMedicoPacientes,TbPergunta,TbReceitaAlimentarPadraos,TbReceitaMedicaPadraos
    {
        ModelState.Remove("IdUser");
        ModelState.Remove("IdContrato");
        if (ModelState.IsValid)
        {
            // 1. Salvar o Contrato primeiro para obter seu ID
            IdContratoNavigaton.DataInicio = DateTime.UtcNow;
            IdContratoNavigaton.DataFim = IdContratoNavigaton.DataInicio.Value.AddMonths(1);
            _context.Add(IdContratoNavigaton);
            await _context.SaveChangesAsync();

            // 2. Buscar o usuário logado
            var email = User.Identity?.Name;
            if (email == null)
            {
                return NotFound();
            }
            
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound();
            }

            // 3. Associar IDs e salvar o Profissional
            tbprofissional.IdContrato = IdContratoNavigaton.IdContrato;
            tbprofissional.IdUser = user.Id;
            _context.Add(tbprofissional);
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Index));
        }
        ViewData["IdCidade"] = new SelectList(_context.TbCidades, "IdCidade", "Nome");
        ViewData["IdPlano"] = new SelectList(_context.TbPlanos, "Idplano", "Nome");
        ViewData["IdTipoAcesso"] = new SelectList(_context.TbTipoAcessos, "IdTipoAcesso", "Nome");
        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Edit/5
    public async Task<IActionResult> Edit(int? idprofissional)
    {
        if (idprofissional == null)
        {
            return NotFound();
        }

        var tbprofissional = await _context.TbProfissionals.FindAsync(idprofissional);
        if (tbprofissional == null)
        {
            return NotFound();
        }
        return View(tbprofissional);
    }

    // POST: TBPROFISSIONALS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idprofissional, [Bind("IdProfissional,IdTipoProfissional,IdContrato,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario,IdCidadeNavigation,IdContratoNavigation,IdTipoAcessoNavigation,TbHoraPacienteProfissionals,TbMedicoPacientes,TbPergunta,TbReceitaAlimentarPadraos,TbReceitaMedicaPadraos")] TbProfissional tbprofissional)
    {
        if (idprofissional != tbprofissional.IdProfissional)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tbprofissional);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TbProfissionalExists(tbprofissional.IdProfissional))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        TbProfissional? tbprofissional = await _context.TbProfissionals
            .Include(t => t.IdCidadeNavigation)
            .Include(t => t.IdContratoNavigation)
            .Include(t => t.IdTipoAcessoNavigation)
            .FirstOrDefaultAsync(m => m.IdProfissional == id);
        if (tbprofissional == null)
        {
            return NotFound();
        }

        return View(tbprofissional);
    }

    // POST: TBPROFISSIONALS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tbprofissional = await _context.TbProfissionals.FindAsync(id);
        if (tbprofissional != null)
        {
            _context.TbProfissionals.Remove(tbprofissional);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TbProfissionalExists(int? id)
    {
        return _context.TbProfissionals.Any(e => e.IdProfissional == id);
    }
}
