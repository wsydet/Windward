const element = (selector: string): HTMLElement => {
  const found: HTMLElement | null = document.querySelector(selector);
  if (!found) throw new Error(`编辑器缺少控件 ${selector}`);
  return found;
};

export function setupWorkbench(): void {
  element('.terrain-studio').classList.add('layer-workbench');
  const mechanismOption: HTMLOptionElement = document.createElement('option');
  mechanismOption.value = 'mechanism'; mechanismOption.textContent = '机关';
  element('#layer-kind').append(mechanismOption);
  const actions: HTMLElement = element('.room-heading > div:last-child');
  const more: HTMLDetailsElement = document.createElement('details');
  more.className = 'workbench-more';
  more.innerHTML = '<summary>更多操作</summary><div class="workbench-popover"></div>';
  const extra: HTMLElement = more.querySelector('div')!;
  for (const id of ['camera-report', 'reference', 'restore-room', 'copy-selection', 'paste-selection']) {
    extra.append(element(`#${id}`));
  }
  actions.prepend(element('#copy-original-room'));
  element('#copy-original-room').textContent = '一键复制左侧';
  element('#room-shape').textContent = '修改房间形状';
  const ports: HTMLButtonElement = document.createElement('button');
  ports.dataset.panel = 'ports';
  ports.textContent = '出入口设置';
  actions.append(ports, more);

  const toolbar: HTMLElement = element('.toolbar');
  const common: HTMLElement = element('.toolbar .tools');
  common.append(element('#undo'), element('#redo'));
  const reset: HTMLButtonElement = document.createElement('button');
  reset.id = 'reset-view'; reset.textContent = '一键恢复位置';
  reset.title = '将左右房间各自居中，并恢复完整可见的缩放；不移动地块';
  common.append(reset);
  const body: HTMLDivElement = document.createElement('div');
  body.id = 'body-palette';
  const palette: HTMLElement = element('#palette-panel');
  palette.prepend(body);
  body.innerHTML = '<div class="palette-kicker">规则材质 · 选中即可自动铺设</div>'
    + '<p id="active-material" class="active-material"></p><div class="palette-brushes"></div>';
  const brushes: HTMLElement = body.querySelector('.palette-brushes')!;
  brushes.append(element('#rule-brush'), element('#rule-fill'));
  body.append(element('#rule-palette'));
  const detail: HTMLDetailsElement = element('#rule-tiles-section') as HTMLDetailsElement;
  detail.open = false;
  detail.querySelector('summary')!.textContent = '细节微调 · 29形 / 变体 / 特殊片';
  detail.prepend(element('#terrain-fill').closest('label')!);
  // A summary must remain first for native keyboard and disclosure behavior.
  detail.prepend(detail.querySelector('summary')!);
  detail.append(element('#terrain-policy'));
  body.append(detail);
  element('#terrain-mode').closest('label')!.setAttribute('hidden', '');
  element('#terrain-material').closest('label')!.setAttribute('hidden', '');
  element('#paint-layer').closest('label')!.setAttribute('hidden', '');
  for (const help of Array.from(palette.children)) {
    if (help.matches('p.help')) help.setAttribute('hidden', '');
  }
  const fitControl: HTMLElement = element('#fit');
  fitControl.remove();
  const secondary: HTMLElement | null = toolbar.querySelector('.tools + .tools');
  secondary?.remove();
  const display: HTMLDetailsElement = document.createElement('details');
  display.className = 'workbench-more display-settings';
  display.innerHTML = '<summary>显示设置</summary><div class="workbench-popover"></div>';
  const views: HTMLElement = element('.view-options');
  const controls: HTMLElement = display.querySelector('div')!;
  for (const id of ['guides', 'death-zones', 'actors', 'calibration', 'white-frame', 'safety-opacity']) {
    controls.append(element(`#${id}`).closest('label')!);
  }
  views.insertBefore(display, element('#zoom-label'));
  views.insertBefore(fitControl, element('#zoom-label'));
  controls.append(element('#camera-notice'));
  const layers: HTMLButtonElement = document.createElement('button');
  layers.dataset.panel = 'layers'; layers.textContent = '图层管理';
  const review: HTMLButtonElement = document.createElement('button');
  review.dataset.panel = 'review'; review.textContent = '修改清单';
  const blueprint: HTMLButtonElement = document.createElement('button');
  blueprint.id = 'unity-blueprint'; blueprint.textContent = '关卡连线蓝图';
  extra.append(layers, review, blueprint);
  element('.right-tabs').hidden = true;
  const heading: HTMLElement = element('.properties > .section-label');
  heading.id = 'context-title';
  const intro: HTMLParagraphElement = document.createElement('p');
  intro.id = 'context-help'; intro.className = 'context-help';
  heading.after(intro);
  const selection: HTMLElement = element('.selection-controls');
  const selectionDetail: HTMLDetailsElement = document.createElement('details');
  selectionDetail.className = 'selection-disclosure';
  selectionDetail.innerHTML = '<summary>选区微调与对齐</summary>';
  selection.before(selectionDetail); selectionDetail.append(selection);
  const platform: HTMLDivElement = document.createElement('div');
  platform.id = 'platform-panel'; platform.hidden = true;
  selectionDetail.before(platform);
  element('#hazards-panel > p.help').textContent =
    '荆棘在主体后方，埋入地面的部分由主体遮住。选择下方图形铺设；保留原碰撞和伤害关联。';
  element('.properties .info-card').hidden = true;
  setupOperationTabs(actions, toolbar, views);

}

export function showWorkbenchPanel(panel: string): void {
  const names: Record<string, [string, string]> = {
    layers: ['图层管理', '控制显示与编辑范围；实体碰撞随主体维护。'],
    ports: ['出入口设置', '点击房间边缘设置接口，操作可撤销。'],
    review: ['修改清单', '核对本关草稿，确认后导出。'],
    hazards: ['危险地形', '选择荆棘图形，或调整坠落区域。'],
    mechanisms: ['机关', '选择已有机关整体移动，也可添加蘑菇。'],
    pickups: ['贴纸与拾取物', '选择现有物件，保持原奖励身份。'],
    platform: ['单向平台', '选中现有平台整体移动；保留单向碰撞。'],
  };
  for (const name of ['palette', 'layers', 'pickups', 'hazards', 'mechanisms', 'ports', 'review', 'platform']) {
    element(`#${name}-panel`).hidden = name !== panel;
  }
  document.querySelectorAll<HTMLElement>('[data-panel]').forEach((button: HTMLElement): void => {
    button.classList.toggle('active', button.dataset.panel === panel);
  });
  if (names[panel]) {
    element('#context-title').textContent = names[panel][0];
    element('#context-help').textContent = names[panel][1];
  }
}

export function syncWorkbenchPalette(group: string, material: string): void {
  const titles: Record<string, [string, string]> = {
    body: ['主体地形', '先选材质自动铺设，需要修边时再展开29形。'],
    background: ['背景', '只显示主体后方可用的规则背景和独立物件。'],
    decoration: ['普通装饰', '覆盖在主体上，显示在玩家下方。'],
    occlusion: ['玩家前遮挡', '只显示允许遮挡玩家的装饰。'],
    protection: ['保护边', '通过中间的房形与出入口设置调整保护范围。'],
  };
  const shortcut: HTMLElement | null = document.querySelector('#current-layer-shortcut');
  if (shortcut) shortcut.textContent = `编辑层：${({body:'主体',background:'背景',decoration:'普通装饰',occlusion:'玩家前遮挡',hazard:'危险地形',platform:'单向平台',mechanism:'机关',pickup:'拾取物',protection:'保护边'} as Record<string,string>)[group] ?? '自定义'}`;
  const title: [string, string] = titles[group] ?? ['图层素材', '选择中间的图层，查看对应素材。'];
  element('#context-title').textContent = title[0];
  element('#context-help').textContent = title[1];
  element('#body-palette').hidden = group !== 'body';
  element('#canonical-palette').hidden = !['body', 'background', 'decoration', 'occlusion'].includes(group);
  element('#active-material').textContent = `当前：${material}`;
  element('#tile-info').hidden = true;
}

function setupOperationTabs(actions: HTMLElement, toolbar: HTMLElement, views: HTMLElement): void {
  const heading: HTMLElement = element('.room-heading');
  const tabs: HTMLDivElement = document.createElement('div');
  tabs.className = 'operation-tabs'; tabs.setAttribute('role', 'tablist');
  tabs.setAttribute('aria-label', '画布操作');
  const deck: HTMLDivElement = document.createElement('div');
  deck.className = 'operation-deck';
  heading.after(tabs, deck);
  const entries: [string, string, HTMLElement[]][] = [
    ['edit', '常用编辑', [toolbar, element('#quick-layers')]],
    ['room', '房间与出入口', [actions, element('#dimensions'), element('#theme-label')]],
    ['view', '视图', [views]],
  ];
  const buttons: HTMLButtonElement[] = [];
  const panels: HTMLElement[] = [];
  const activate = (index: number): void => {
    buttons.forEach((button: HTMLButtonElement, n: number): void => {
      button.setAttribute('aria-selected', String(n === index));
      button.tabIndex = n === index ? 0 : -1;
      panels[n].hidden = n !== index;
    });
    // Canvas dimensions follow its parent; notify the existing renderer after layout.
    window.dispatchEvent(new Event('resize'));
  };
  entries.forEach(([id, label, nodes]: [string, string, HTMLElement[]], index: number): void => {
    const button: HTMLButtonElement = document.createElement('button');
    button.id = `operation-tab-${id}`; button.type = 'button';
    button.textContent = label; button.setAttribute('role', 'tab');
    button.setAttribute('aria-controls', `operation-panel-${id}`);
    const panel: HTMLDivElement = document.createElement('div');
    panel.id = `operation-panel-${id}`; panel.setAttribute('role', 'tabpanel');
    panel.setAttribute('aria-labelledby', button.id);
    panel.append(...nodes); deck.append(panel); tabs.append(button);
    buttons.push(button); panels.push(panel);
    button.onclick = (): void => activate(index);
    button.onkeydown = (event: KeyboardEvent): void => {
      if (!['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(event.key)) return;
      event.preventDefault();
      const next: number = event.key === 'Home' ? 0 : event.key === 'End' ? entries.length - 1
        : (index + (event.key === 'ArrowRight' ? 1 : -1) + entries.length) % entries.length;
      activate(next); buttons[next].focus();
    };
  });
  const current: HTMLButtonElement = document.createElement('button');
  current.id = 'current-layer-shortcut'; current.type = 'button';
  current.textContent = '编辑层：主体'; current.title = '切换到常用编辑与图层';
  current.onclick = (): void => activate(0);
  heading.append(current, element('#room-comparison'));
  activate(0);
}
