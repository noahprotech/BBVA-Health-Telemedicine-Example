import { Component, OnInit, OnDestroy, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../core/services/chat.service';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../core/models/user.model';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatToolbarModule,
    MatListModule,
    MatInputModule,
    MatFormFieldModule,
    FormsModule
  ],
  template: `
    <div class="chat-container">
      <mat-toolbar class="chat-header">
        <button mat-icon-button (click)="goBack()">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <span class="chat-title">Chat with {{ otherUserName }}</span>
        <div class="spacer"></div>
        <button mat-icon-button (click)="toggleInfo()">
          <mat-icon>info</mat-icon>
        </button>
      </mat-toolbar>

      <div class="chat-content">
        <div class="messages-container" #messagesContainer>
          <div *ngFor="let message of messages" class="message" [class.sent]="message.sent">
            <div class="message-avatar">
              <mat-icon>{{ message.sent ? 'person' : 'person_outline' }}</mat-icon>
            </div>
            <div class="message-content">
              <div class="message-text">{{ message.content }}</div>
              <div class="message-time">{{ message.timestamp | date:'short' }}</div>
            </div>
          </div>
          <div *ngIf="messages.length === 0" class="no-messages">
            <mat-icon>chat_bubble_outline</mat-icon>
            <p>No messages yet. Start the conversation!</p>
          </div>
        </div>

        <div class="chat-input-container">
          <mat-form-field appearance="outline" class="message-input-field">
            <mat-label>Type a message...</mat-label>
            <input 
              matInput 
              [(ngModel)]="newMessage" 
              (keyup.enter)="sendMessage()"
              placeholder="Type a message...">
          </mat-form-field>
          <button 
            mat-fab 
            color="primary" 
            (click)="sendMessage()" 
            [disabled]="!newMessage.trim()"
            class="send-button">
            <mat-icon>send</mat-icon>
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .chat-container {
      height: 100vh;
      display: flex;
      flex-direction: column;
      background: #f5f5f5;
    }
    
    .chat-header {
      background: #1976d2;
      color: white;
      position: fixed;
      top: 64px;
      left: 0;
      right: 0;
      z-index: 1000;
    }
    
    .chat-title {
      font-size: 1.1rem;
      font-weight: 500;
    }
    
    .spacer {
      flex: 1 1 auto;
    }
    
    .chat-content {
      flex: 1;
      display: flex;
      flex-direction: column;
      margin-top: 64px;
      height: calc(100vh - 64px);
    }
    
    .messages-container {
      flex: 1;
      overflow-y: auto;
      padding: 16px;
      background: white;
    }
    
    .message {
      display: flex;
      margin-bottom: 16px;
      align-items: flex-start;
    }
    
    .message.sent {
      flex-direction: row-reverse;
    }
    
    .message-avatar {
      width: 40px;
      height: 40px;
      border-radius: 50%;
      background: #e0e0e0;
      display: flex;
      align-items: center;
      justify-content: center;
      margin: 0 8px;
    }
    
    .message.sent .message-avatar {
      background: #1976d2;
      color: white;
    }
    
    .message-content {
      max-width: 70%;
    }
    
    .message-text {
      background: #f1f1f1;
      padding: 12px 16px;
      border-radius: 18px;
      word-wrap: break-word;
    }
    
    .message.sent .message-text {
      background: #1976d2;
      color: white;
    }
    
    .message-time {
      font-size: 0.8rem;
      color: #666;
      margin-top: 4px;
      text-align: right;
    }
    
    .message.sent .message-time {
      text-align: left;
    }
    
    .no-messages {
      text-align: center;
      color: #666;
      padding: 40px 20px;
    }
    
    .no-messages mat-icon {
      font-size: 3rem;
      width: 3rem;
      height: 3rem;
      margin-bottom: 16px;
    }
    
    .chat-input-container {
      padding: 16px;
      background: white;
      border-top: 1px solid #e0e0e0;
      display: flex;
      align-items: center;
      gap: 12px;
    }
    
    .message-input-field {
      flex: 1;
    }
    
    .send-button {
      width: 48px;
      height: 48px;
    }
    
    @media (max-width: 768px) {
      .message-content {
        max-width: 85%;
      }
      
      .chat-input-container {
        padding: 12px;
      }
    }
  `]
})
export class ChatComponent implements OnInit, OnDestroy {
  @ViewChild('messagesContainer', { static: false }) messagesContainer!: ElementRef;

  otherUserId: string = '';
  otherUserName: string = 'Unknown User';
  currentUser: User | null = null;
  messages: any[] = [];
  newMessage = '';
  private messageInterval: any;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private chatService: ChatService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.currentUser = this.authService.getCurrentUser();
    this.otherUserId = this.route.snapshot.paramMap.get('userId') || '';
    
    if (this.otherUserId) {
      this.loadMessages();
      this.startMessagePolling();
    }
  }

  ngOnDestroy() {
    if (this.messageInterval) {
      clearInterval(this.messageInterval);
    }
  }

  loadMessages() {
    if (!this.currentUser) return;

    this.chatService.getConversationAsync(this.currentUser.id, this.otherUserId).subscribe({
      next: (messages) => {
        this.messages = messages.map(msg => ({
          ...msg,
          sent: msg.senderId === this.currentUser?.id
        }));
        this.scrollToBottom();
      },
      error: (error) => {
        console.error('Error loading messages:', error);
      }
    });
  }

  sendMessage() {
    if (!this.newMessage.trim() || !this.currentUser) return;

    this.chatService.sendMessageAsync(
      this.currentUser.id,
      this.otherUserId,
      this.newMessage,
      0 // Text message
    ).subscribe({
      next: (message) => {
        this.messages.push({
          ...message,
          sent: true
        });
        this.newMessage = '';
        this.scrollToBottom();
      },
      error: (error) => {
        console.error('Error sending message:', error);
      }
    });
  }

  startMessagePolling() {
    this.messageInterval = setInterval(() => {
      this.loadMessages();
    }, 2000); // Poll every 2 seconds
  }

  scrollToBottom() {
    setTimeout(() => {
      if (this.messagesContainer) {
        this.messagesContainer.nativeElement.scrollTop = this.messagesContainer.nativeElement.scrollHeight;
      }
    }, 100);
  }

  goBack() {
    this.router.navigate(['/dashboard']);
  }

  toggleInfo() {
    // Implement user info modal
  }
}
