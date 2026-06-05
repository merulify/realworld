import 'zone.js';
import 'zone.js/testing';
import { describe, it, expect, beforeEach, afterEach, beforeAll, vi } from 'vitest';
import { TestBed, getTestBed } from '@angular/core/testing';
import { BrowserDynamicTestingModule, platformBrowserDynamicTesting } from '@angular/platform-browser-dynamic/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import DraftsComponent from './drafts.component';
import { ArticlesService } from '../../services/articles.service';
import { By } from '@angular/platform-browser';

const makeDraft = (slug: string, title: string, updatedAt = '2026-06-04') => ({
  slug,
  title,
  description: 'Desc',
  body: 'Body',
  tagList: [],
  createdAt: '2026-06-04',
  updatedAt,
  favorited: false,
  favoritesCount: 0,
  readCount: 0,
  author: { username: 'testuser', bio: '', image: null, following: false },
});

describe('DraftsComponent', () => {
  beforeAll(() => {
    getTestBed().initTestEnvironment(BrowserDynamicTestingModule, platformBrowserDynamicTesting());
  });
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [DraftsComponent],
      providers: [provideRouter([])],
    });
  });

  afterEach(() => {
    TestBed.resetTestingModule();
  });

  it('should show empty state when user has no drafts', async () => {
    TestBed.overrideProvider(ArticlesService, {
      useValue: { queryDrafts: () => of({ articles: [], articlesCount: 0 }) },
    });

    const fixture = TestBed.createComponent(DraftsComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;
    expect(text).toContain('no saved drafts');
  });

  it('should render draft titles when drafts exist', async () => {
    const drafts = [makeDraft('draft-1', 'First Draft'), makeDraft('draft-2', 'Second Draft')];
    TestBed.overrideProvider(ArticlesService, {
      useValue: { queryDrafts: () => of({ articles: drafts, articlesCount: 2 }) },
    });

    const fixture = TestBed.createComponent(DraftsComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const headings = fixture.debugElement.queryAll(By.css('h1'));
    const titles = headings.map(h => h.nativeElement.textContent.trim());
    expect(titles).toContain('First Draft');
    expect(titles).toContain('Second Draft');
  });

  it('should link each draft to the editor in draft mode', async () => {
    const drafts = [makeDraft('my-draft', 'My Draft')];
    TestBed.overrideProvider(ArticlesService, {
      useValue: { queryDrafts: () => of({ articles: drafts, articlesCount: 1 }) },
    });

    const fixture = TestBed.createComponent(DraftsComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const links = fixture.debugElement.queryAll(By.css('a.preview-link'));
    expect(links.length).toBeGreaterThan(0);
    expect(links[0].nativeElement.getAttribute('href')).toContain('/editor/my-draft');
  });

  it('should call queryDrafts with pagination offset when changing page', async () => {
    const queryDraftsSpy = vi.fn().mockReturnValue(
      of({ articles: Array.from({ length: 5 }, (_, i) => makeDraft(`d-${i}`, `Draft ${i}`)), articlesCount: 25 })
    );
    TestBed.overrideProvider(ArticlesService, { useValue: { queryDrafts: queryDraftsSpy } });

    const fixture = TestBed.createComponent(DraftsComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    fixture.componentInstance.setPage(2);
    await fixture.whenStable();
    fixture.detectChanges();

    expect(queryDraftsSpy).toHaveBeenCalledTimes(2);
    expect(queryDraftsSpy).toHaveBeenLastCalledWith({ limit: 20, offset: 20 });
  });
});
