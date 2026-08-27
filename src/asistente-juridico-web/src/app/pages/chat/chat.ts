import { Component, ElementRef, signal, ViewChild, computed } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from '../../services/auth.service';
import { ConsultaService } from '../../services/consulta.service';
import { ChatMessage } from '../../models/consulta.models';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './chat.html',
  styleUrl: './chat.scss'
})
export class ChatComponent {
  @ViewChild('messagesEnd') messagesEnd!: ElementRef;

  messages = signal<ChatMessage[]>([]);
  loading  = signal(false);
  input    = new FormControl('', [Validators.required, Validators.minLength(20)]);
  userName = computed(() => this.auth.currentUser()?.fullName?.split(' ')[0] ?? 'Abogado');

  constructor(private auth: AuthService, private consulta: ConsultaService) {}

  send(): void {
    const text = this.input.value?.trim();
    if (!text || text.length < 20 || this.loading()) return;

    this.messages.update(msgs => [...msgs, { role: 'user', content: text, timestamp: new Date() }]);
    this.input.setValue('');
    this.loading.set(true);
    this.scrollToBottom();

    this.consulta.analyze({ caseText: text }).subscribe({
      next: res => {
        this.messages.update(msgs => [...msgs,
          { role: 'assistant', content: res.answer, timestamp: new Date(), response: res }
        ]);
        this.loading.set(false);
        this.scrollToBottom();
      },
      error: () => {
        this.messages.update(msgs => [...msgs, {
          role: 'assistant',
          content: 'Ocurrió un error al procesar la consulta. Por favor intente nuevamente.',
          timestamp: new Date()
        }]);
        this.loading.set(false);
        this.scrollToBottom();
      }
    });
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.send();
    }
  }

  logout(): void { this.auth.logout(); }

  private scrollToBottom(): void {
    setTimeout(() => this.messagesEnd?.nativeElement?.scrollIntoView({ behavior: 'smooth' }), 100);
  }
}
