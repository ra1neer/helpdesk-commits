int slaHours = categoryId == 1 ? 4 : 24; ticket.SlaDeadline = DateTime.UtcNow.AddHours(slaHours);
