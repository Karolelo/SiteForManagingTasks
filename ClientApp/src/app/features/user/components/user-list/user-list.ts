import {Component, inject, OnInit} from '@angular/core';
import {MatCard, MatCardActions, MatCardHeader, MatCardSubtitle, MatCardTitle} from '@angular/material/card';
import {MatButton} from '@angular/material/button';
import {UserService} from '../../../../core/services/user.service';
import {UserModel} from '../../../../core/models/user.model';
import {Router} from '@angular/router';
import {MatDialog} from '@angular/material/dialog';
import {ErrorWarningDialog} from '../../../../shared/components/error-warning-dialog/error-warning-dialog';

@Component({
  selector: 'app-user-list',
  imports: [
    MatCardHeader,
    MatCard,
    MatCardTitle,
    MatCardSubtitle,
    MatButton,
    MatCardActions
  ],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit{
  private userService = inject(UserService);
  private router = inject(Router);
  readonly dialog = inject(MatDialog);
  users: UserModel[] = [];


   ngOnInit(): void {
    this.userService.getAllUsers().subscribe({
     next: (users) => this.users = users,
     error: (err)=> this.dialog.open(ErrorWarningDialog, {
       data: {
         errorType: 'Error during getting user',
         errorMessage: err.error.errors
       }
     })
    })
   }

   goToUsersTasks(userId: number): void {
      this.router.navigate(['assignments',userId]);
   }

}
