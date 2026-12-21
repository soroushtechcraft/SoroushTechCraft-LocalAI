import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
interface ModelItem {name:string;size?:number}
interface Health {status:string;runtime:{connected:boolean;endpoint:string}}
@Component({selector:'stc-root',standalone:true,imports:[CommonModule,FormsModule],template:`
<main class="shell"><aside class="sidebar"><div class="brand"><b>STC</b><div><strong>LOCAL AI</strong><small>STUDIO</small></div></div><p class="side-label">WORKSPACE</p><div class="nav active">◈ &nbsp; AI Chat</div><p class="side-label">RUNTIME</p><div class="runtime"><i [class.online]="connected"></i>{{connected?'Ollama connected':'Ollama offline'}}</div><small class="endpoint">{{endpoint}}</small><div class="side-foot">PRIVATE BY DESIGN<br><span>LOCAL-FIRST · NO CLOUD</span></div></aside>
<section class="content"><header><div><small>LOCAL INFERENCE WORKSPACE</small><h1>AI Studio</h1></div><button (click)="refresh()">Refresh status ↻</button></header>
<section class="stats"><article><small>RUNTIME STATUS</small><strong [class.good]="connected">{{connected?'Connected':'Not connected'}}</strong><p>Ollama local service</p></article><article><small>AVAILABLE MODELS</small><strong>{{models.length}}</strong><p>Models detected locally</p></article><article><small>DATA MODE</small><strong>Local</strong><p>SQLite persistence enabled</p></article></section>
<section class="workspace"><article class="panel chat"><div class="panel-head"><div><small>CONVERSATION</small><h2>Chat with a local model</h2></div><span class="tag">● LOCAL</span></div><div class="messages"><div class="empty" *ngIf="!answer&&!busy"><div class="orb">✳</div><h3>Your local AI workspace</h3><p>Select an installed model and send a prompt. Inference runs through your local Ollama service.</p></div><div class="user" *ngIf="prompt">{{prompt}}</div><div class="assistant" *ngIf="answer">{{answer}}</div><div class="assistant" *ngIf="busy&&!answer">Generating locally…</div></div>
<div class="composer"><label>MODEL<select [(ngModel)]="selectedModel"><option value="">Select a model</option><option *ngFor="let m of models" [value]="m.name">{{m.name}}</option></select></label><textarea [(ngModel)]="draft" (keydown.enter)="onEnter($event)" rows="3" placeholder="Message your local model…"></textarea><div class="compose-bottom"><small>Prompts are sent to the configured local Ollama endpoint.</small><button class="send" [disabled]="busy||!draft.trim()||!selectedModel" (click)="send()">{{busy?'Generating…':'Send prompt ↑'}}</button></div></div></article>
<aside class="panel models"><div class="panel-head"><div><small>OLLAMA LIBRARY</small><h2>Installed models</h2></div><button class="mini" (click)="refresh()">↻</button></div><div class="no-models" *ngIf="!models.length">No models detected.<code>ollama pull qwen2.5:7b</code></div><div class="model" *ngFor="let m of models"><div><b>{{m.name}}</b><small>{{formatSize(m.size)}}</small></div><button class="mini" (click)="selectedModel=m.name">Use</button></div><div class="pull"><label>PULL A MODEL</label><input [(ngModel)]="pullName" placeholder="e.g. qwen2.5:7b"><button (click)="pull()" [disabled]="pulling||!pullName.trim()">{{pulling?'Pulling…':'Pull model'}}</button><small>{{pullStatus}}</small></div></aside></section><footer>STC LOCALAI STUDIO <span>YOUR AI · YOUR HARDWARE · YOUR DATA</span></footer></section></main>`})
export class AppComponent implements OnInit {
 private readonly http=inject(HttpClient);
 connected=false;endpoint='http://127.0.0.1:11434';models:ModelItem[]=[];selectedModel='';conversationId:string|null=null;draft='';prompt='';answer='';busy=false;pulling=false;pullName='';pullStatus='';
 ngOnInit():void{this.refresh()}
 refresh():void{
  this.http.get<Health>('/api/health').subscribe({next:x=>{this.connected=x.runtime.connected;this.endpoint=x.runtime.endpoint},error:()=>this.connected=false});
  this.http.get<{models?:ModelItem[]}>('/api/models').subscribe({next:x=>{this.models=x.models??[];if(!this.selectedModel&&this.models.length)this.selectedModel=this.models[0].name},error:()=>this.models=[]});
 }
 async send():Promise<void>{
  const message=this.draft.trim();if(!message||!this.selectedModel||this.busy)return;
  this.prompt=message;this.draft='';this.answer='';this.busy=true;
  try{
   const response=await fetch('/api/chat',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({model:this.selectedModel,message,conversationId:this.conversationId})});
   if(!response.ok||!response.body)throw new Error('Chat request failed');
   const reader=response.body.getReader();const decoder=new TextDecoder();let buffer='';
   while(true){const part=await reader.read();if(part.done)break;buffer+=decoder.decode(part.value,{stream:true});const lines=buffer.split('\n');buffer=lines.pop()??'';
    for(const line of lines){if(!line.startsWith('data: ')||line==='data: [DONE]')continue;try{const event=JSON.parse(line.slice(6)) as {token?:string;conversationId?:string};if(event.conversationId)this.conversationId=event.conversationId;this.answer+=event.token??''}catch{/* ignore malformed SSE event */}}
   }
  }catch{this.answer='Request failed. Verify that the API and Ollama are running.'}finally{this.busy=false}
 }
 onEnter(event:Event):void{const key=event as KeyboardEvent;if(!key.shiftKey){key.preventDefault();void this.send()}}
 pull():void{this.pulling=true;this.pullStatus='Downloading through Ollama…';this.http.post('/api/models/pull',{name:this.pullName.trim()}).subscribe({next:()=>{this.pullStatus='Model pull completed';this.pulling=false;this.pullName='';this.refresh()},error:()=>{this.pullStatus='Pull failed. Check Ollama and model name.';this.pulling=false}})}
 formatSize(bytes?:number):string{return bytes?(bytes/1024/1024/1024).toFixed(1)+' GB':'Local model'}
}