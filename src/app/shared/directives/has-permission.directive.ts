import { Directive, Input, TemplateRef, ViewContainerRef, inject } from '@angular/core';
import { PermissionService } from '../../core/services/permission.service';

@Directive({
  selector: '[hasPermission]',
  standalone: true
})
export class HasPermissionDirective {
  private templateRef = inject(TemplateRef<any>);
  private viewContainer = inject(ViewContainerRef);
  private permissionService = inject(PermissionService);
  private hasView = false;

  @Input() set hasPermission(permission: string | string[]) {
    const isGranted = Array.isArray(permission)
      ? this.permissionService.hasAnyPermission(permission)
      : this.permissionService.hasPermission(permission);

    if (isGranted && !this.hasView) {
      this.viewContainer.createEmbeddedView(this.templateRef);
      this.hasView = true;
    } else if (!isGranted && this.hasView) {
      this.viewContainer.clear();
      this.hasView = false;
    }
  }
}
