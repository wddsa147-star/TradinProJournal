public async Task<IActionResult> OnPostAsync(int id)
{
    var userId = _userManager.GetUserId(User);

    if (string.IsNullOrEmpty(userId))
    {
        return Unauthorized();
    }


    var trade = await _context.Trades
        .FirstOrDefaultAsync(t =>
            t.Id == id &&
            t.UserId == userId);


    if (trade == null)
    {
        return NotFound();
    }


    if (string.IsNullOrWhiteSpace(Input.Symbol))
    {
        ModelState.AddModelError("Input.Symbol", "Symbol is required.");
    }
    else if (Input.Symbol.Length > 20)
    {
        ModelState.AddModelError("Input.Symbol", "Symbol cannot exceed 20 characters.");
    }

    if (Input.Quantity <= 0)
    {
        ModelState.AddModelError("Input.Quantity", "Quantity must be greater than zero.");
    }

    if (Input.EntryPrice <= 0)
    {
        ModelState.AddModelError("Input.EntryPrice", "Entry price must be greater than zero.");
    }

    if (Input.ExitPrice.HasValue && Input.ExitPrice.Value <= 0)
    {
        ModelState.AddModelError("Input.ExitPrice", "Exit price must be greater than zero.");
    }

    if (Input.StopLossPrice.HasValue && Input.StopLossPrice.Value <= 0)
    {
        ModelState.AddModelError("Input.StopLossPrice", "Stop loss must be greater than zero.");
    }

    if (Input.StrategyId.HasValue)
    {
        var validStrategy = await _context.Strategies
            .AnyAsync(s => s.Id == Input.StrategyId.Value && s.UserId == userId && !s.IsDeleted);

        if (!validStrategy)
        {
            ModelState.AddModelError("Input.StrategyId", "Invalid Strategy.");
        }
    }


    if (!ModelState.IsValid)
    {
        await PopulateDropdownsAsync(userId);
        return Page();
    }


    // ================================
    // UPDATE ONLY ALLOWED FIELDS
    // ================================

    trade.Symbol = Input.Symbol?.Trim().ToUpper() ?? trade.Symbol;
    trade.Type = Input.Type;

    trade.EntryPrice = Input.EntryPrice;
    trade.ExitPrice = Input.ExitPrice;
    // AUDIT FIX 1: StopLossPrice update mapped
    trade.StopLossPrice = Input.StopLossPrice;

    trade.Quantity = Input.Quantity;

    trade.StrategyId = Input.StrategyId;

    trade.Notes = Input.Notes?.Trim();


    // ================================
    // AUTO CALCULATIONS
    // ================================

    if (trade.ExitPrice.HasValue)
    {
        decimal pnlPerUnit = trade.Type == TradeType.Buy
            ? (trade.ExitPrice.Value - trade.EntryPrice)
            : (trade.EntryPrice - trade.ExitPrice.Value);

        trade.NetPnL = pnlPerUnit * trade.Quantity;

        if (trade.NetPnL > 0)
        {
            trade.Status = TradeStatus.Win;
        }
        else if (trade.NetPnL < 0)
        {
            trade.Status = TradeStatus.Loss;
        }
        else
        {
            trade.Status = TradeStatus.BreakEven;
        }

        if (!trade.ExitDate.HasValue)
        {
            trade.ExitDate = DateTime.UtcNow;
        }

        // AUDIT FIX 2: RiskAmount reset handling if StopLoss is removed
        if (trade.StopLossPrice.HasValue && trade.StopLossPrice.Value > 0)
        {
            trade.RiskAmount = Math.Abs(trade.EntryPrice - trade.StopLossPrice.Value) * trade.Quantity;
        }
        else
        {
            trade.RiskAmount = 0;
        }

        trade.RewardAmount = Math.Abs(trade.ExitPrice.Value - trade.EntryPrice) * trade.Quantity;

        if (trade.ExitDate.HasValue)
        {
            trade.DurationMinutes = (int)(trade.ExitDate.Value - trade.EntryDate).TotalMinutes;
        }
    }
    else
    {
        trade.NetPnL = 0;
        trade.Status = TradeStatus.Open;
        trade.ExitDate = null;
        trade.RiskAmount = 0;
        trade.RewardAmount = 0;
        trade.DurationMinutes = null;
    }


    trade.UpdatedAt = DateTime.UtcNow;


    await _context.SaveChangesAsync();


    return RedirectToPage("./Index");
}