<script lang="ts">
	import BorderBeam from "$lib/components/borderBeam.svelte";
    import Button from "$lib/components/button.svelte";
    const message = "Drawshowcase";
    const user = "Derick";
    let count = $state(0);
    let doubleCount = $derived(count * 2);

    $effect(() => {
        console.log(count++)
    });

</script>

<h1>Welcome {user}</h1>
<h1>This is {message}</h1>

<div class="bg-indigo-1 text-white p-4 rounded-xl">
  Accent color works 💫
</div>


<p>Visit <a href="https://svelte.dev/docs/kit">svelte.dev/docs/kit</a> to read the documentation</p>

<button onclick={() => count++} >Incrementar {count} {doubleCount}</button>



<button class="w-10/12 border-2 border-indigo">a</button>