import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Article } from '../../models/article.model';
import { ArticlesService } from '../../services/articles.service';
import { LoadingState } from '../../../../core/models/loading-state.model';

@Component({
  selector: 'app-drafts-page',
  templateUrl: './drafts.component.html',
  imports: [RouterLink, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export default class DraftsComponent implements OnInit {
  articles = signal<Article[]>([]);
  articlesCount = signal(0);
  loading = signal<LoadingState>(LoadingState.NOT_LOADED);
  readonly LoadingState = LoadingState;
  page = signal(1);
  readonly pageSize = 20;

  private readonly articlesService = inject(ArticlesService);
  private readonly destroyRef = inject(DestroyRef);

  ngOnInit(): void {
    this.loadDrafts();
  }

  loadDrafts(offset = 0): void {
    this.loading.set(LoadingState.LOADING);
    this.articlesService
      .queryDrafts({ limit: this.pageSize, offset })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ articles, articlesCount }) => {
          this.articles.set(articles);
          this.articlesCount.set(articlesCount);
          this.loading.set(LoadingState.LOADED);
        },
        error: () => {
          this.loading.set(LoadingState.LOADED);
        },
      });
  }

  get totalPages(): number[] {
    return Array.from(
      { length: Math.ceil(this.articlesCount() / this.pageSize) },
      (_, i) => i + 1,
    );
  }

  setPage(pageNumber: number): void {
    if (pageNumber !== this.page()) {
      this.page.set(pageNumber);
      this.loadDrafts(this.pageSize * (pageNumber - 1));
    }
  }
}
