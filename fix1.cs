catch (Exception ex) { if (ticket != null) _db.Tickets.Remove(ticket); await _db.SaveChangesAsync(); Log.Error(ex, "Failed to create ticket, compensated"); return BadRequest(); }
