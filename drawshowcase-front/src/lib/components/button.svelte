<script lang="ts">
    export let buttonText : string;
</script>

<button class="btn-fill w-1/2" >{buttonText}</button>

<style>
    .btn-fill {
        padding: 12px 16px;
        background: #4338CA;
        color: white;
        border: none;
        border-radius: 4px;
    }
</style>