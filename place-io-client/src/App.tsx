import {Component, createEffect, createSignal, onMount} from 'solid-js';
import {ApiAddress} from "./Constant";

const App: Component = () => {
    interface CachedPixel{
        x: number;
        y: number;
       r: number;
        g: number;
       b: number;
    }
    // x, y, dx, dy
    const [coordinate, setCoordinate] = createSignal([-200, 200, 200, -200])
    const [cachedPixels, setCachedPixels] = createSignal<CachedPixel[]>([]);

    let canvas: HTMLCanvasElement = null!;

    createEffect(async ()=>{
        if(canvas){
            let coord = coordinate();
            let res = await fetch(new URL(`/api/pixel/get-group?x=${coord[0]}&y=${coord[1]}&dx=${coord[2]}&dy=${coord[3]}`,ApiAddress));
            if(res.ok){
                const json = await res.json();
                setCachedPixels([...cachedPixels(), ...json])

            }



        }

    })
    createEffect(()=>{
        const context  =canvas.getContext('2d');
        if(context){
            for (let p of cachedPixels()){

                context.fillStyle = `rgb(${p.r}, ${p.g}, ${p.b})`;

                context.fillRect(p.x + canvas.width / 2, canvas.height / 2 + p.y, 1, 1 );

            }

        }
    })

    return (
        <canvas id={"canvas"} ref={canvas} width={400} height={400} style={{zoom: 2, "image-rendering": "pixelated"}}>

        </canvas>

    );
};

export default App;
